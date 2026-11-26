using System.Collections.Generic;
using System.Linq;
using Code.Combat.Attacks;
using Code.Entities;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Players.AttackSystem;
using Code.Players.AttackSystem.Data;
using Code.Players.AttackSystem.Runtime;
using Code.Souls.Core;
using Code.Utility.Properties;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Combat
{
    public abstract class ComboAttackComponent : MonoBehaviour, IModule, IAfterInitModule
    {
        public UnityEvent OnAttackStartEvent;
        public UnityEvent OnAttackEvent;
        public UnityEvent OnAttackSuccessEvent;
        public UnityEvent OnNormalHitEvent;
        public UnityEvent OnComboFinisherHitEvent;
        public UnityEvent OnPowerHitEvent;
        public UnityEvent OnCriticalHitEvent;
        public UnityEvent OnKillHitEvent;

        [Header("Reference Stat")]
        [SerializeField] private StatSO damageStatData;
        [SerializeField] private StatSO attackSpeedStatData;

        [SerializeField] private float attackSpeed = 0.7f;
        [SerializeField] private float comboResetTime = 0.1f;

        [SerializeField] private PropertyDataSO attackSpeedParam;
        [SerializeField] private PropertyDataSO comboCountParam;
        [SerializeField] private PropertyDataSO comboTypeParam;

        private EntityAnimator _animator;
        private EntityRenderer _renderer;
        private EntityAnimatorTrigger _animatorTrigger;
        protected EntityStatCompo _statComponent;

        protected Entity _owner;
        protected Dictionary<AttackComboDataSO, AttackComboHandler> _attackComboDict;
        private readonly AttackComboProgress _comboProgress = new();

        private AttackActionDataSO _currentActionData;
        private HashSet<IDamageable> _currentHits = new();
        private Dictionary<IDamageable, Vector3> _currentHitPoints = new();

        public AttackActionDataSO CurrentActionData => _currentActionData;
        public Entity Owner => _owner;
        public EntityRenderer Renderer => _renderer;
        
        public IReadOnlyCollection<IDamageable> CurrentHits => _currentHits;
        public IReadOnlyDictionary<IDamageable, Vector3> CurrentHitPoints => _currentHitPoints;
        
        public bool IsCurrentAttackCritical { get; protected set; }
        public bool HasCurrentAttackKill { get; protected set; }
        public bool IsCurrentAttackFinisher() => _comboProgress.IsFinisher;
        public bool IsCurrentAttackPower =>
            _currentActionData?.attackData?.attackType == AttackType.Power;

        public int MaxComboCount => CurrentComboData?.MaxComboCount ?? 0;

        public bool IsLastAttackSuccess => _comboProgress.LastAttackSuccess;
        public bool IsCurrentHitSuccess { get; private set; }
        public bool CanAttack { get; protected set; }

        public AttackComboDataSO CurrentComboData => _comboProgress.Combo;
        public AttackComboGroupSO CurrentComboGroup => _comboProgress.Group;
        public AttackComboDataSO NextLinkageCombo { get; private set; }
        public bool IsComboChainActive => _comboProgress.IsChainActive(Time.time, comboResetTime);
        protected bool CanProcessAttackTrigger =>
            _comboProgress.IsAttackInProgress;

        public float AttackSpeed
        {
            get => attackSpeed;
            set
            {
                attackSpeed = value;
                _animator.SetParam(attackSpeedParam, attackSpeed);
            }
        }

        public int CurrentComboNumber => _comboProgress.CurrentIndex;
        public int NextComboNumber => _comboProgress.NextIndex;

        public virtual void Initialize(ModuleOwner owner)
        {
            _attackComboDict = new Dictionary<AttackComboDataSO, AttackComboHandler>();
            _owner = owner as Entity;

            _animator = owner.GetModule<EntityAnimator>();
            _renderer = owner.GetModule<EntityRenderer>();
            _animatorTrigger = owner.GetModule<EntityAnimatorTrigger>();
            _statComponent = owner.GetModule<EntityStatCompo>();

            Debug.Assert(_animator != null, "state variable: entity animator is null");
            Debug.Assert(_renderer != null, "state variable: entity renderer is null");
            Debug.Assert(_animatorTrigger != null, "state variable: animator trigger is null");
            Debug.Assert(_statComponent != null, "state variable: stat component is null");

            var animatorIds = new HashSet<int>();
            foreach (var comboHandler in GetComponentsInChildren<AttackComboHandler>())
            {
                var data = comboHandler.AttackComboData;
                if (data == null || data.MaxComboCount == 0)
                {
                    Debug.LogError($"Missing or empty attack combo on {comboHandler.name}", comboHandler);
                    continue;
                }
                
                if (!_attackComboDict.TryAdd(data, comboHandler))
                    Debug.LogError($"Duplicate handler for {data.name}", comboHandler);
                
                if (!animatorIds.Add(data.animatorComboId))
                    Debug.LogError($"Duplicate Animator combo ID {data.animatorComboId} on {data.name}", comboHandler);
            }

            _comboProgress.Clear();
            CanAttack = true;
        }

        public virtual void AfterInitialize()
        {
            _owner.OnHitEvent.AddListener(HandleHitEvent);

            _comboProgress.OnCurrentIndexChanged += HandleCurrentComboNumberChanged;
            HandleCurrentComboNumberChanged(CurrentComboNumber);
            
            AttackSpeed = _statComponent.SubscribeStat(attackSpeedStatData, HandleAttackSpeedChange, attackSpeed);
        }

        protected virtual void OnDestroy()
        {
            if (_owner != null) _owner.OnHitEvent.RemoveListener(HandleHitEvent);
            
            _comboProgress.OnCurrentIndexChanged -= HandleCurrentComboNumberChanged;
            
            if (_statComponent != null)
                _statComponent.UnSubscribeStat(attackSpeedStatData, HandleAttackSpeedChange);
        }
        
        public void AttackHandlerInitialize(ISoulTypeSettable soulTypeSettable)
        {
            foreach (var attackComboHandler in _attackComboDict.Values)
            {
                attackComboHandler.Initialize(_owner, soulTypeSettable);
            }
        } 

        public void SubscribeAttackTrigger()
        {
            _animatorTrigger.OnAttackTrigger -= HandleAttackTrigger;
            _animatorTrigger.OnAttackTrigger += HandleAttackTrigger;
        }
        
        public void UnSubscribeAttackTrigger() => _animatorTrigger.OnAttackTrigger -= HandleAttackTrigger;

        private void HandleAttackSpeedChange(StatSO stat, float currentValue, float previousValue) =>
            AttackSpeed = currentValue;
        
        private void HandleCurrentComboNumberChanged(int idx)
        {
            if (_animator != null) _animator.SetParam(comboCountParam, idx);
        }

        private void HandleHitEvent(int damage)
        {
            ClearComboNumber();
        }

        protected virtual void HandleAttackTrigger()
        {
            if (!CanProcessAttackTrigger) return;
            if (!TryGetAttackHandler(CurrentComboData, out AttackComboHandler handler))
            {
                Debug.LogError($"Missing attack handler for {CurrentComboData}", this);
                return;
            }
            
            bool success = handler.ComboAttack(CurrentComboNumber, damageStatData, out _currentActionData,
                out HashSet<IDamageable> hits, out Dictionary<IDamageable, Vector3> hitPoints, out bool isCritical);
            
            _comboProgress.RecordHit(success);
            IsCurrentHitSuccess = success;
            
            _currentHits = hits ?? new HashSet<IDamageable>();
            _currentHitPoints = hitPoints ?? new Dictionary<IDamageable, Vector3>();
            IsCurrentAttackCritical = isCritical;
            HasCurrentAttackKill = _currentHits.Any(hit => hit is Entity { IsDead: true });
            
            OnAttackEvent?.Invoke();
        }

        public bool TryGetAttackHandler(AttackComboDataSO combo, out AttackComboHandler handler)
        {
            handler = null;
            return combo != null && _attackComboDict != null &&
                   _attackComboDict.TryGetValue(combo, out handler) && handler != null;
        }

        //공격 콤보에서 사용
        public AttackDataSO Attack(AttackComboGroupSO group)
        {
            var combo = _comboProgress.SelectCombo(group, Time.time, comboResetTime);
            return StartAttack(combo, group);
        }

        ///대시, 차징, 달리기 공격같은 곳에서 사용
        public AttackDataSO Attack(AttackComboDataSO combo) => StartAttack(combo, null);

        private AttackDataSO StartAttack(AttackComboDataSO combo, AttackComboGroupSO group)
        {
            if (!CanAttack) return null;
            if (!TryGetAttackHandler(combo, out var handler) || combo.MaxComboCount == 0)
            {
                Debug.LogError($"Missing or empty attack combo: {combo}", this);
                ClearComboNumber();
                return null;
            }

            int index = _comboProgress.GetNextComboIndex(combo, group, Time.time, comboResetTime);
            if (index < 0 || index >= combo.MaxComboCount || combo[index] == null || combo[index].attackData == null)
            {
                Debug.LogError($"Invalid action {index} on {combo.name}", this);
                ClearComboNumber();
                return null;
            }

            _comboProgress.Start(combo, group, Time.time, comboResetTime);
            _currentActionData = combo[index];
            
            _currentHits.Clear();
            _currentHitPoints.Clear();
            
            IsCurrentAttackCritical = false;
            IsCurrentHitSuccess = false;
            HasCurrentAttackKill = false;
            
            _animator.SetParam(comboTypeParam, combo.animatorComboId);

            handler.InitializeCastDamage();
            OnAttackStartEvent?.Invoke();
            return _currentActionData.attackData;
        }

        public AttackDataSO LinkageAttack()
        {
            if (NextLinkageCombo != null)
                return Attack(NextLinkageCombo);

            Debug.LogWarning("Next linkage combo is not assigned", this);
            return null;
        }

        public void RefreshComboTimer()
        {
            _comboProgress.FinishAttack(Time.time);
        }

        public void ClearComboNumber()
        {
            _comboProgress.Clear();
            IsCurrentHitSuccess = false;
        }

        public void SetCanAttack(bool canAttack) => CanAttack = canAttack;

        public void SetNextLinkageAttack(AttackComboDataSO combo) => NextLinkageCombo = combo;
    }
}
