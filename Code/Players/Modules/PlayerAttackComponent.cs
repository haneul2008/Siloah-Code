using System.Collections.Generic;
using System.Linq;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Entities;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Players.AttackSystem;
using Code.Utility.Properties;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players.Modules
{
    public class PlayerAttackComponent : MonoBehaviour, IModule, IAfterInitModule
    {
        public UnityEvent OnAttackStartEvent;
        public UnityEvent OnAttackEvent;
        public UnityEvent OnAttackSuccessEvent;
        public UnityEvent OnNormalHitEvent;
        public UnityEvent OnComboFinisherHitEvent;
        public UnityEvent OnRunAndAttackHitEvent;
        public UnityEvent OnDashAttackHitEvent;
        public UnityEvent OnPowerHitEvent;
        public UnityEvent OnCriticalHitEvent;
        public UnityEvent OnKillHitEvent;

        [Header("Detector")]
        [SerializeField] private TargetDetector immovableTargetCheckDetector;
        [SerializeField] private DetectorDataSO immovableTargetDetectData;

        [Header("Reference Stat")]
        [SerializeField] private StatSO damageStatData;
        [SerializeField] private StatSO attackSpeedStatData;
        [SerializeField] private StatSO criticalPercentStatData;

        [SerializeField] private float attackSpeed = 0.7f;
        [SerializeField] private float comboResetTime = 0.1f;
        [SerializeField] private float powerAtkCritUpgradeValue = 0.12f;

        [SerializeField] private PropertyDataSO attackSpeedParam;
        [SerializeField] private PropertyDataSO comboCountParam;
        [SerializeField] private PropertyDataSO comboTypeParam;

        private EntityAnimator _animator;
        private EntityRenderer _renderer;
        private EntityAnimatorTrigger _animatorTrigger;
        private EntityStatCompo _statComponent;

        private Entity _owner;
        private Dictionary<AttackComboType, AttackComboHandler> _attackComboDict;

        private AttackActionDataSO _currentActionData;
        private HashSet<IDamageable> _currentHits = new();
        private Dictionary<IDamageable, Vector3> _currentHitPoints = new();

        public AttackActionDataSO CurrentActionData => _currentActionData;
        public Entity Owner => _owner;
        public EntityRenderer Renderer => _renderer;
        public IReadOnlyCollection<IDamageable> CurrentHits => _currentHits;
        public IReadOnlyDictionary<IDamageable, Vector3> CurrentHitPoints => _currentHitPoints;
        public bool IsCurrentAttackCritical { get; private set; }
        public bool HasCurrentAttackKill { get; private set; }
        public bool IsCurrentAttackFinisher { get; private set; }
        public bool IsCurrentAttackPower =>
            _currentActionData?.attackData?.attackType == AttackType.Power;
        public bool IsCurrentRunAndAttack =>
            CurrentComboType == AttackComboType.RUN_ATTACK;
        public bool IsCurrentDashAttack =>
            CurrentComboType == AttackComboType.DASH_ATTACK;


        public int MaxComboCount =>
            _attackComboDict.GetValueOrDefault(CurrentComboType)?.AttackComboData.MaxComboCount ?? 0;

        public bool IsLastAttackSuccess { get; private set; }
        public bool CanAttack { get; private set; }

        public AttackComboType CurrentComboType { get; private set; }
        public AttackComboType NextLinkageType { get; private set; }

        private int _currentComboNumber;
        private float _lastAttackTime;

        public float AttackSpeed
        {
            get => attackSpeed;
            set
            {
                attackSpeed = value;
                _animator.SetParam(attackSpeedParam, attackSpeed);
            }
        }

        public int CurrentComboNumber
        {
            get => _currentComboNumber;
            private set
            {
                _currentComboNumber = value;
                _animator.SetParam(comboCountParam, _currentComboNumber);
            }
        }

        public void Initialize(ModuleOwner owner)
        {
            _attackComboDict = new Dictionary<AttackComboType, AttackComboHandler>();
            _owner = owner as Entity;

            _animator = owner.GetModule<EntityAnimator>();
            _renderer = owner.GetModule<EntityRenderer>();
            _animatorTrigger = owner.GetModule<EntityAnimatorTrigger>();
            _statComponent = owner.GetModule<EntityStatCompo>();

            Debug.Assert(_animator != null, "state variable: entity animator is null");
            Debug.Assert(_renderer != null, "state variable: entity renderer is null");
            Debug.Assert(_animatorTrigger != null, "state variable: animator trigger is null");
            Debug.Assert(_statComponent != null, "state variable: stat component is null");

            GetComponentsInChildren<AttackComboHandler>().ToList().ForEach(comboHandler =>
            {
                comboHandler.Initialize(_owner);
                _attackComboDict.TryAdd(comboHandler.AttackComboData.comboType, comboHandler);
            });

            IsLastAttackSuccess = false;
            CanAttack = true;
        }

        public void AfterInitialize()
        {
            _owner.OnHitEvent.AddListener(HandleHitEvent);
            AttackSpeed = _statComponent.SubscribeStat(attackSpeedStatData, HandleAttackSpeedChange, attackSpeed);
        }

        private void OnDestroy()
        {
            _owner.OnHitEvent.RemoveListener(HandleHitEvent);
            _statComponent.UnSubscribeStat(attackSpeedStatData, HandleAttackSpeedChange);
        }

        public void SubscribeAttackTrigger() => _animatorTrigger.OnAttackTrigger += HandleAttackTrigger;
        public void UnSubscribeAttackTrigger() => _animatorTrigger.OnAttackTrigger -= HandleAttackTrigger;

        private void HandleAttackSpeedChange(StatSO stat, float currentValue, float previousValue) =>
            AttackSpeed = currentValue;

        private void HandleHitEvent(int damage)
        {
            ClearComboNumber();
        }

        private void HandleAttackTrigger()
        {
            if (!_attackComboDict.TryGetValue(CurrentComboType, out AttackComboHandler handler) || handler == null)
            {
                Debug.LogError($"damage caster type is null: {CurrentComboType}");
                return;
            }

            IsCurrentAttackFinisher = CurrentComboNumber >= MaxComboCount - 1;

            if (IsCurrentAttackFinisher)
            {
                _statComponent.AddModifier(criticalPercentStatData, this, powerAtkCritUpgradeValue);
            }
            
            IsLastAttackSuccess = handler.ComboAttack(CurrentComboNumber, damageStatData, out _currentActionData,
                out HashSet<IDamageable> hits, out Dictionary<IDamageable, Vector3> hitPoints, out bool isCritical);

            _statComponent.RemoveModifier(criticalPercentStatData, this);
            
            _currentHits = hits ?? new HashSet<IDamageable>();
            _currentHitPoints = hitPoints ?? new Dictionary<IDamageable, Vector3>();
            IsCurrentAttackCritical = isCritical;
            HasCurrentAttackKill = _currentHits.Any(hit => hit is Entity { IsDead: true });

            CurrentComboNumber = (CurrentComboNumber + 1) % MaxComboCount;

            OnAttackEvent?.Invoke();

            if (!IsLastAttackSuccess) return;

            ComboManager.Instance.AddCombo();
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
            else if (IsCurrentAttackFinisher)
                OnComboFinisherHitEvent?.Invoke();
            else
                OnNormalHitEvent?.Invoke();
        }

        public AttackDataSO Attack(AttackComboType comboType)
        {
            if (!CanAttack) return null;

            if (Time.time > comboResetTime + _lastAttackTime)
                ClearComboNumber();

            if (CurrentComboType != comboType)
                ClearComboNumber();

            OnAttackStartEvent?.Invoke();

            CurrentComboType = comboType;
            _animator.SetParam(comboTypeParam, (int)comboType);

            AttackComboHandler handler = _attackComboDict.GetValueOrDefault(CurrentComboType);
            
            if (handler == null)
                return null;
            
            handler.InitializeCastDamage();
            return handler.GetCurrentAttackComboData(CurrentComboNumber);
        }

        public AttackDataSO LinkageAttack()
        {
            if(NextLinkageType != AttackComboType.NONE)
                return Attack(NextLinkageType);

            Debug.LogWarning("Next linkage combo type is none");
            return null;
        }

        public void RefreshComboTimer()
        {
            _lastAttackTime = Time.time;
        }

        public void ClearComboNumber()
        {
            IsLastAttackSuccess = false;
            IsCurrentAttackFinisher = false;
            CurrentComboNumber = 0;
        }

        public void SetCanAttack(bool canAttack) => CanAttack = canAttack;

        public bool IsImmovableTargetCheck()
        {
            return immovableTargetCheckDetector?.CheckTargetDetected(immovableTargetDetectData, out _) ?? false;
        }

        public void SetNextLinkageAttackType(AttackComboType type) => NextLinkageType = type;
    }
}
