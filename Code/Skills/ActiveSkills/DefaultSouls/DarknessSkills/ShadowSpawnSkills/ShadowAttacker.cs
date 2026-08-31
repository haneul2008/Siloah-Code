using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Entities.FSM;
using Code.Entities.Modules;
using Code.Players;
using Code.Skills.Core;
using Code.Utility;
using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.ShadowSpawnSkills
{
    public class ShadowAttacker : SkillSummon<ShadowSpawnSkillDataSO>, IAttackable
    {
        public UnityEvent OnRushEvent;
        public UnityEvent OnAttackEvent;
        public UnityEvent OnAttackSuccessEvent;
        
        public Transform AttackerTrm => transform;

        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private StateDataSO idleState;
        [SerializeField] private PlayParticleVFX initEffect;
        [SerializeField] private PlayParticleVFX releaseEffect;

        private readonly Queue<EntityAction> _actionQueue = new Queue<EntityAction>();
        private EntityAnimator _animator;
        private EntityRenderer _renderer;
        private ShaderPropertyModule _propertyModule;
        private PropertyDataSO _currentStateAnim;
        private Tween _phaseTween;
        private Tween _rushTween;
        private Tween _attackEndTween;

        private bool _isTrackingOff;
        private float _xOffset;
        private float _lastSpawnTime;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);
            
            HealthModule health = Owner.GetModule<HealthModule>();
            health.OnHitEvent.AddListener(HandleOwnerHit);
            
            _animator = GetModule<EntityAnimator>();
            _renderer = GetModule<EntityRenderer>();
            _propertyModule = GetModule<ShaderPropertyModule>();

            float xDir = EntityUtility.GetFacingDirection(Owner).x;
            
            _xOffset = _castedData.trackingOffset.x * xDir;
            Vector3 startPos = Owner.transform.position;
            startPos.x += _xOffset;
            startPos.y += _castedData.trackingOffset.y;
            startPos.z += _castedData.trackingOffset.z;
            
            transform.position = startPos;
            
            initEffect?.PlayVFX(transform.position, transform.rotation);
            
            _propertyModule.SetValue(_castedData.phaseProperty, 0f);
            PhaseTo(1f);
        }

        public override void Release()
        {
            base.Release();
            
            HealthModule health = Owner.GetModule<HealthModule>();
            health.OnHitEvent.RemoveListener(HandleOwnerHit);
            
            releaseEffect?.PlayVFX(transform.position, transform.rotation);
            
            PhaseTo(0f, () =>
            {
                _rushTween?.Kill();
                _attackEndTween?.Kill();
                Destroy(gameObject);
            });
        }

        private void PhaseTo(float endValue, Action onComplete = null)
        {
            PropertyDataSO phaseProperty = _castedData.phaseProperty;
            
            _phaseTween?.Kill();
            _phaseTween = DOTween.To(() => _propertyModule.GetValue<float>(phaseProperty),
                value => _propertyModule.SetValue(phaseProperty, value),
                endValue, _castedData.phaseSpeed)
                .SetSpeedBased()
                .OnComplete(() => onComplete?.Invoke());
        }

        public void RecordInfo(EntityAction action) => _actionQueue.Enqueue(action);

        public void Update()
        {
            ExecuteEntityActions();

            if (_isTrackingOff)
            {
                _xOffset = transform.position.x - Owner.transform.position.x;
            }
        }

        private void ExecuteEntityActions()
        {
            while (_actionQueue.Count > 0 && _actionQueue.Peek().recordTime + _castedData.actionDelay <= Time.time)
            {
                EntityAction action = _actionQueue.Dequeue();
                ChangeAnimation(action.animParam, action.animValue);
                ExecuteAttack(action);
            }
            
            if (_isTrackingOff == false)
            {
                float currentFacing = EntityUtility.GetFacingDirection(Owner).x;
                ExecuteMovement(currentFacing);
                ChangeAnimation(_castedData.trackingAnim, true);
            }
        }

        private void ChangeAnimation(PropertyDataSO param, object value)
        {
            if (param is null) return;

            if (IsStateAnimation(value))
            {
                if (_currentStateAnim is not null)
                    _animator.SetParam(_currentStateAnim, false);

                _currentStateAnim = param;
            }

            _animator.SetParam(param, value);
            _animator.ForceUpdate();
        }

        private void ExecuteAttack(EntityAction action)
        {
            if (action.isAttackStart && Owner is Player player && player.CheckIsAirborne() == false) //임시 조건문
            {
                Vector3 offset = _castedData.attackOffset;
                offset.x *= action.facingDirection;
                Vector3 attackPos = action.position + offset;
                RushTo(attackPos);
                _renderer.SetFacingRight(action.facingDirection > 0);

                _isTrackingOff = true;
                
                OnAttackEvent?.Invoke();
            }
            else if (action.castDamage)
            {
                action.damageContext.KnockbackMultiplier = 0f;
                action.damageContext.DamageMultiplier = _castedData.damageMultiplier;
                
                damageCaster.StartCasting();
                damageCaster.CastDamage(action.damageCasterData, action.damageContext, out HashSet<IDamageable> hits);

                if (hits.Count > 0)
                {
                    ComboManager.Instance.AddCombo();
                    OnAttackSuccessEvent?.Invoke();
                }
                
                _attackEndTween?.Kill();
                _attackEndTween = DOVirtual.DelayedCall(_castedData.attackEndDelay, () => _isTrackingOff = false);
            }
        }

        private void ExecuteMovement(float facingDirection)
        {
            float targetXOffset = _castedData.trackingOffset.x * facingDirection;

            _xOffset = Mathf.Lerp(_xOffset, targetXOffset, _castedData.trackingFactor * Time.deltaTime);

            Vector3 targetPos = Owner.transform.position;
            targetPos.x += _xOffset;
            targetPos.y += _castedData.trackingOffset.y;
            targetPos.z += _castedData.trackingOffset.z;

            transform.position = targetPos;

            _renderer.SetFacingRight(facingDirection > 0);
        }

        private void RushTo(Vector3 pos, Action onComplete = null)
        {
            _lastSpawnTime = float.MinValue;
            bool isAlreadyAttackState = _isTrackingOff;

            _rushTween?.Kill();

            _rushTween = transform.DOMove(pos, _castedData.rushSpeed)
                .SetEase(Ease.Linear)
                .SetSpeedBased()
                .OnUpdate(() => SpawnAfterImage(isAlreadyAttackState))
                .OnComplete(() => onComplete?.Invoke());
            
            OnRushEvent?.Invoke();
        }

        private void HandleOwnerHit(IDamageContext arg0, int arg1)
        {
            _rushTween?.Kill();
            _isTrackingOff = false;
            ChangeAnimation(_castedData.trackingAnim, true);
        }

        private void SpawnAfterImage(bool isAlreadyAttackState)
        {
            if (isAlreadyAttackState || _lastSpawnTime + _castedData.afterImageSpawnDelay > Time.time) return;

            Vector3 pos = transform.position;
            pos.z += 0.01f;
            
            AfterImageContext context = new AfterImageContext(this, pos,
                transform.eulerAngles, _renderer.Sprite, _renderer.IsFacingRight,
                _castedData.afterImageDuration, _castedData.afterImageFadeTime, false);

            _renderer.CreateAfterImage(_castedData.afterImageItem, context);

            _lastSpawnTime = Time.time;
        }

        private bool IsStateAnimation(object paramType) => paramType is bool;
    }
}