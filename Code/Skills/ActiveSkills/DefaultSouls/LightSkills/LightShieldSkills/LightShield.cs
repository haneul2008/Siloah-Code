using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Entities.Modules;
using Code.Extensions;
using Code.Skills.Core;
using Code.Statuses;
using Code.Utility.Properties.Shaders;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.LightShieldSkills
{
    public class LightShield : SkillSummon<LightShieldSKillDataSO>, IAttackable
    {
        [Inject] private ComboManager _comboManager;

        public Transform AttackerTrm => transform;

        public UnityEvent OnMoveStartEvent;
        public UnityEvent OnAttackSuccessEvent;
        
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private PlayParticleVFX emberEffect;
        
        private Vector3 _dir;
        private Sequence _moveSeq;
        private Tween _dissolveTween;
        private ShaderPropertyModule _propertyModule;
        private bool _isComboStacked;
        private bool _isUnFold;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            Init();
            MoveShield();
        }

        private void Init()
        {
            EntityRenderer ownerRenderer = Owner.GetModule<EntityRenderer>();
            Vector3 dir = ownerRenderer.IsFacingRight ? Vector3.right : Vector3.left;
            
            _dir = dir;
            transform.localScale = new Vector3(1, 1, 0);

            float yAngle = dir.x >= 1 ? 0 : 180;
            transform.eulerAngles = new Vector3(0, yAngle, 0);
            
            _propertyModule = GetModule<ShaderPropertyModule>();
        }

        private void MoveShield()
        {
            _moveSeq = DOTween.Sequence();
            _moveSeq.Append(transform.DOScaleZ(1, _castedData.shieldUnfoldDuration).SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    _isUnFold = true;
                    OnMoveStartEvent?.Invoke();
                    emberEffect.PlayVFX(transform.position, Quaternion.identity);
                }));
            
            _moveSeq.Append(transform.DOMoveX(transform.position.x + _dir.x * _castedData.moveAmount, _castedData.moveDuration));
            
            _moveSeq.OnComplete(EndMove);
        }

        private void EndMove()
        {
            emberEffect.StopVFX();
            _moveSeq.Kill();
            _dissolveTween = _propertyModule.SetValueTo(_castedData.dissolveProperty,
                1f, _castedData.dissolveDuration, Release);
        }

        private void OnTriggerEnter(Collider other)
        {
            if(_isUnFold == false || _dissolveTween != null || other.gameObject.IsSameLayer(targetLayer) == false) return;

            if (!damageCaster.ApplyDamageAndKnockBack(other.transform, _damageContext, out IDamageable hit)) return;

            OnAttackSuccessEvent?.Invoke();

            if (_isComboStacked == false)
            {
                _isComboStacked = true;
                _comboManager.AddCombo();
            }
            
            if(hit is IStatusHandler statusHandler == false) return;

            foreach (StatusPayLoad payLoad in _castedData.statusPayloads)
            {
                statusHandler.ApplyStatus(payLoad);
            }
        }

        public override void Release()
        {
            _moveSeq?.Kill();
            _dissolveTween?.Kill();
            Destroy(gameObject);
        }
    }
}
