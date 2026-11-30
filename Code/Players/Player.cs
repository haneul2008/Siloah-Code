using System;
using Code.Combat.Attacks;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Entities.FSM;
using Code.Entities.Modules;
using Code.Players.Modules;
using Code.Souls.Core;
using DependencyInjection.Runtime;
using Input;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players
{
    [Provide(typeof(Player))]
    public class Player : StateMachineUseEntity, IAttackable, IAttackSource
    {
        public UnityEvent<IDamageContext, int> OnAnyHitFeedbackEvent;
        public UnityEvent OnNormalHitFeedbackEvent;
        public UnityEvent OnPowerHitFeedbackEvent;
        public UnityEvent OnAirborneHitFeedbackEvent;
        public UnityEvent OnDeathHitFeedbackEvent;
        public UnityEvent OnGroundImpactFeedbackEvent;

        public UnityEvent OnDeathEndEvent;
        
        [field: SerializeField] public PlayerInputSO PlayerInput { get; private set; }
        
        [Header("Damage Feedback")]
        [Tooltip("최대 체력 대비 한 번에 받은 피해 비율이 이 값 이상이면 Power Hit로 처리합니다.")]
        [SerializeField, Range(0f, 1f)] private float powerHitDamageRatio = 0.15f;
        [Tooltip("공격의 수평 넉백 세기가 이 값 이상이면 Power Hit로 처리합니다.")]
        [SerializeField, Min(0f)] private float powerHitKnockbackPower = 2.5f;
        
        public Transform AttackerTrm { get; private set; }
        public PlayerData PlayerData { get; private set; }
        public Vector3 LastHitDirection { get; private set; } = Vector3.right;
        public IAttackSource Source => null;

        private PlayerSoulManagement _soulManagement;
        private EntityRenderer _renderer;
        private bool _waitForGroundImpactFeedback;
        
        protected override void Awake()
        {
            base.Awake();
            
            PlayerData = GetModule<PlayerData>();
            _renderer = GetModule<EntityRenderer>();
            _soulManagement = GetModule<PlayerSoulManagement>();
            
            Debug.Assert(PlayerData != null, $"player data is not found : {gameObject.name}");
            Debug.Assert(_renderer != null, $"entity renderer is not found : {gameObject.name}");
            Debug.Assert(_soulManagement != null, $"soul management is not found : {gameObject.name}");

            AttackerTrm = transform;
        }

        protected override void HandleStopBound() { /*일단 아무것도 안함*/ }

        public override bool CheckIsAirborne()
        {
            return _stateMachine.IsCurrentState("AIRBORNE") || !_movement.IsGrounded;
        }

        public override SoulType GetSoulType() => _soulManagement.CurrentSoulType;

        public override void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier)
        {
            if (!CheckCanKnockback(knockBackData, knockbackMultiplier)) return;
            
            if (knockBackData.useAirBone || CheckIsAirborne())
                ChangeState("AIRBORNE");
            else
                ChangeState("HIT");
            
            base.KnockBack(knockBackData, xDirection, knockbackMultiplier); 
        }
        
        public override bool TakeDamage(IDamageContext context)
        {
            if (IsDead || !base.TakeDamage(context)) return false;

            Transform attackerTrm = context.Attacker?.AttackerTrm;
            if (attackerTrm != null)
                FaceAttackerNextFrame(attackerTrm.position.x > AttackerTrm.position.x);

            return true;
        }

        private async void FaceAttackerNextFrame(bool isFacingRight)
        {
            try
            {
                await Awaitable.NextFrameAsync(destroyCancellationToken);
                if (_renderer != null)
                    _renderer.SetFacingRight(isFacingRight);
            }
            catch (OperationCanceledException)
            {
            }
        }

        protected override void HandleHitEvent(IDamageContext context, int finalDamage)
        {
            AfterTakeDamage();
            PlayDamageFeedback(context, finalDamage);
            base.HandleHitEvent(context, finalDamage);
        }

        private void PlayDamageFeedback(IDamageContext context, int finalDamage)
        {
            OnAnyHitFeedbackEvent?.Invoke(context, finalDamage);

            bool isAirborneHit = context.AttackData?.knockBackData?.useAirBone ?? false;
            if (isAirborneHit)
                _waitForGroundImpactFeedback = true;

            if (IsDead)
            {
                OnDeathHitFeedbackEvent?.Invoke();
                return;
            }

            if (isAirborneHit)
            {
                OnAirborneHitFeedbackEvent?.Invoke();
                return;
            }

            if (IsPowerHit(context, finalDamage))
            {
                OnPowerHitFeedbackEvent?.Invoke();
                return;
            }

            OnNormalHitFeedbackEvent?.Invoke();
        }

        private bool IsPowerHit(IDamageContext context, int finalDamage)
        {
            float damageRatio = _healthModule.MaxHealth > 0
                ? (float)finalDamage / _healthModule.MaxHealth
                : 0f;

            if (damageRatio >= powerHitDamageRatio)
                return true;

            if (context.AttackData?.knockBackData == null || context is not IKnockbackContext knockbackContext)
                return false;

            float knockbackPower = context.AttackData.knockBackData.horizontalPower
                                   * Mathf.Max(0f, knockbackContext.KnockbackMultiplier);
            return knockbackPower >= powerHitKnockbackPower;
        }

        protected override void AfterInitialize()
        {
            base.AfterInitialize();
            _movement.OnLandedEvent.AddListener(HandleGroundImpactFeedback);
        }

        protected override void OnDestroy()
        {
            if (_movement != null)
                _movement.OnLandedEvent.RemoveListener(HandleGroundImpactFeedback);

            base.OnDestroy();
        }

        private void HandleGroundImpactFeedback()
        {
            if (!_waitForGroundImpactFeedback)
                return;

            _waitForGroundImpactFeedback = false;
            OnGroundImpactFeedbackEvent?.Invoke();
        }
        
        protected override void HandleDeathEvent(IDamageContext _)
        {
            AfterTakeDamage();
            base.HandleDeathEvent(_);
        }

        private void AfterTakeDamage()
        {
            if (CheckIsAirborne() || (!IsDead && !CanKnockback))
                return;
            ChangeState("HIT");
        }

        protected override void Start()
        {
            ChangeState("IDLE");
        }
    }
}
