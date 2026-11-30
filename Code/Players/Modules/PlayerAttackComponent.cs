using DependencyInjection.Runtime;
using Code.Combat;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Entities.StatSystem;
using Code.Players.AttackSystem;
using Code.Players.AttackSystem.Data;
using Code.Players.AttackSystem.Selection;
using Code.Souls.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players.Modules
{
    public partial class PlayerAttackComponent : ComboAttackComponent
    {
        [Inject] private ComboManager _comboManager;

        public UnityEvent OnRunAndAttackHitEvent;
        public UnityEvent OnDashAttackHitEvent;

        [Header("Detector")]
        [SerializeField] private TargetDetector immovableTargetCheckDetector;
        [SerializeField] private DetectorDataSO immovableTargetDetectData;

        [Header("Addition Reference Stat")]
        [SerializeField] private StatSO criticalPercentStatData;
        [SerializeField] private float powerAtkCritUpgradeValue = 0.12f;

        [Header("Normal attack selection")]
        [SerializeField] private AttackComboSelectorSO normalAttackSelector;

        [field: Header("Special attacks")]
        [field: SerializeField] public AttackComboDataSO RunAttackCombo { get; private set; }
        [field: SerializeField] public AttackComboDataSO DashAttackCombo { get; private set; }
        [field: SerializeField] public AttackComboDataSO ChargeAttackCombo { get; private set; }
        
        public bool IsCurrentRunAndAttack =>
            RunAttackCombo != null && CurrentComboData == RunAttackCombo;
        public bool IsCurrentDashAttack =>
            DashAttackCombo != null && CurrentComboData == DashAttackCombo;
        public bool IsCurrentChargeAttack =>
            ChargeAttackCombo != null && CurrentComboData == ChargeAttackCombo;

        public AttackComboGroupSO ResolveNormalComboGroup(bool isGrounded, float height)
        {
            if (normalAttackSelector == null)
            {
                Debug.LogError("Normal attack selector is not assigned", this);
                return null;
            }

            var context = new AttackComboContext(isGrounded, height, IsComboChainActive,
                CurrentComboGroup, CurrentComboData);
            return normalAttackSelector.Resolve(context);
        }

        public override void AfterInitialize()
        {
            base.AfterInitialize();

            ISoulTypeSettable soulTypeSettable = _owner.GetModule<PlayerSoulManagement>();
            Debug.Assert(soulTypeSettable != null, $"{nameof(PlayerSoulManagement)} is not found or PlayerSoulManagement is not {nameof(ISoulTypeSettable)}");
            
            AttackHandlerInitialize(soulTypeSettable);
            InitializeAttackInput();
        }

        protected override void HandleAttackTrigger()
        {
            if (!CanProcessAttackTrigger) return;
            if (!TryGetAttackHandler(CurrentComboData, out _))
            {
                Debug.LogError($"Missing attack handler for {CurrentComboData}", this);
                return;
            }

            if (!IsCurrentChargeAttack && IsCurrentAttackFinisher())
            {
                _statComponent.AddModifier(criticalPercentStatData, this, powerAtkCritUpgradeValue);
            }
            
            //실질적인 공격
            base.HandleAttackTrigger();
            
            _statComponent.RemoveModifier(criticalPercentStatData, this);

            if (!IsCurrentHitSuccess) return;

            _comboManager.AddCombo();
            OnAttackSuccessEvent?.Invoke();

            if (HasCurrentAttackKill)
                OnKillHitEvent?.Invoke();
            else if (IsCurrentAttackCritical)
                OnCriticalHitEvent?.Invoke();
            else if (IsCurrentAttackPower)
                OnPowerHitEvent?.Invoke();
            else if (IsCurrentRunAndAttack)
                OnRunAndAttackHitEvent?.Invoke();
            else if (IsCurrentDashAttack)
                OnDashAttackHitEvent?.Invoke();
            else if (!IsCurrentChargeAttack && IsCurrentAttackFinisher())
                OnComboFinisherHitEvent?.Invoke();
            else
                OnNormalHitEvent?.Invoke();
        }

        public bool IsImmovableTargetCheck()
        {
            return immovableTargetCheckDetector?.CheckTargetDetected(immovableTargetDetectData, out _) ?? false;
        }
    }
}
