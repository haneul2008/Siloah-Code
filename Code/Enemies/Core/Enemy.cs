using Code.Combat;
using Code.Combat.Attacks;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Enemies.Core.Addon;
using Code.Enemies.Core.Colliders;
using Code.Enemies.Core.EnemyModules;
using Code.Enemies.Core.Spawner;
using Code.Entities;
using Code.Entities.Modules;
using Code.Souls.Core;
using Code.Utility.Properties;
using EventSystem;
using Unity.Behavior;
using UnityEngine;

namespace Code.Enemies.Core
{
    public abstract class Enemy : Entity, IAttackable, IAttackSource
    {
        [field:SerializeField] public EntityFinderSO PlayerFinder { get; private set; }
        [field:SerializeField] public GameEventChannelSO FeedbackChannel { get; private set; }
        [field:SerializeField] public BattleManager BattleManager { get; private set; }
        [SerializeField] private AttackDataSO enemyDeadAttackData;

        private EnemyColliderInstaller _colliderInstaller;
        private EnemyAddonController _addonController;
        private EnemyDataSetter _dataSetter;
        
        private EntityAnimator _entityAnimator;
        [SerializeField] private PropertyDataSO bounceProperty;
        
        private SoulType _soulType;
        private EnemyHitReactionGrade _hitReactionGrade;
        protected bool IsKnockbackImmune { get; private set; }
        
        protected bool _isInitialized;
        protected bool _isHitImmune;
        protected bool _suppressHitState;
        protected bool _deferHitReactionToKnockback;
        
        public EnemyRenderer Renderer { get; private set; }
        public EnemySpawnerSO EnemySpawner { get; private set; }
        public StateChange StateChannel { get; private set; }
        public Transform AttackerTrm => transform;
        public BehaviorGraphAgent BtAgent { get; private set; }
        public EnemyDataSO EnemyData { get; private set; }
        public bool IsDeathSpawnSuppressed { get; protected set; }
        public bool WasKilledBySelf { get; private set; }
        public IAttackSource Source => null;

        public override void Initialize()
        {
            if (_isInitialized) return;
            
            base.Initialize();
            
            BtAgent = GetComponent<BehaviorGraphAgent>();
            Renderer = GetModule<EnemyRenderer>();
            _dataSetter = GetModule<EnemyDataSetter>();
            _addonController = GetModule<EnemyAddonController>();
            _colliderInstaller = GetModule<EnemyColliderInstaller>();
            _entityAnimator = GetModule<EntityAnimator>();
            
            Debug.Assert(BtAgent != null, $"{gameObject.name} : BTAgent is null");
        }

        protected override void AfterInitialize()
        {
            if (_isInitialized) return;
            
            _isInitialized = true;
            
            base.AfterInitialize();
            _movement.OnLandedEvent.AddListener(HandleLandedEvent);
        }

        protected virtual void OnDisable()
        {
            EnemySpawner?.CancelSpawn();
        }

        protected override void OnDestroy()
        {
            EnemySpawner?.CancelSpawn();
            base.OnDestroy();
            _movement.OnLandedEvent.RemoveListener(HandleLandedEvent);
        }

        public virtual void SetUpData(EnemyDataSO enemyData)
        {
            WasKilledBySelf = false;
            _hitReactionGrade = enemyData.hitReactionGrade;
            Debug.Assert(_dataSetter != null, $"{gameObject.name} : DataSetter is null");
            Initialize();
            AfterInitialize();

            EnemyData = enemyData;
            _dataSetter.SetEnemyData(enemyData);
            Renderer.Visual.gameObject.SetActive(false);
            IsKnockbackImmune = enemyData.isKnockbackImmune;
            CanKnockback = !enemyData.isStatic;
            SetCombatData(enemyData.combatData);
            BtAgent.Graph = enemyData.btGraph;
            _soulType = enemyData.enemyType;
            _isHitImmune = enemyData.isHitImmune;
            
            BtAgent.Init();
            StateChannel = GetBlackboardVariable<StateChange>("StateChannel").Value;
        }
        
        protected override void HandleHitEvent(IDamageContext context, int finalDamage)
        {
            AfterTakeDamage();

            base.HandleHitEvent(context, finalDamage);

            // 부화 종료 등 강제 처치용 데미지는 사망 처리만 하고 숫자는 표시하지 않는다.
            if (ReferenceEquals(context.Source, this) && context.AttackData == enemyDeadAttackData)
                return;
            
            GameEvent evt = FeedbackEvents.DamageTextFeedbackEvent.Initializer(
                finalDamage,
                transform.position,
                context.IsCritical,
                context.AttackData?.attackType == AttackType.Power,
                IsDead, 
                context is IDamageTextContext damageTextContext ? damageTextContext.ForceColor : default);
            
            FeedbackChannel.RaiseEvent(evt);
        }

        protected override void HandleDeathEvent(IDamageContext context)
        {
            // Preserve the actual cause before Entity invokes its public death event.
            WasKilledBySelf = ReferenceEquals(context?.Source, this)
                              && context.AttackData == enemyDeadAttackData;
            EnemySpawner?.CancelSpawn();
            _suppressHitState = false;
            _isHitImmune = false;
            AfterTakeDamage();
            base.HandleDeathEvent(context);
        }
        
        private void HandleLandedEvent()
        {
            if (!_movement.IsAirborneKnockbackActive)
                return;
            
            //임시 코드
            _entityAnimator.SetParam(bounceProperty);
        }

        protected override void HandleStopBound()
        {
            // 바운드 끝나면 일어나는 상태로 바꿔줌
            StateChannel.SendEventMessage(EnemyStateEnum.WAKEUP);
        }

        public override bool CheckIsAirborne()
        {
            var stateVar = GetBlackboardVariable<EnemyStateEnum>("CurrentState");    
            return stateVar.Value == EnemyStateEnum.AIRBONE;
        }

        public override bool CheckCanKnockback(KnockBackDataSO knockBackData, float knockbackMultiplier)
            => !IsKnockbackImmune && base.CheckCanKnockback(knockBackData, knockbackMultiplier);

        public override void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier)
        {
            if (!CanApplyKnockback(knockBackData, knockbackMultiplier)
                || !CheckCanKnockback(knockBackData, knockbackMultiplier))
            {
                _deferHitReactionToKnockback = false;
                return;
            }

            _deferHitReactionToKnockback = false;

            if (_isHitImmune) return;
            
            base.KnockBack(knockBackData, xDirection, knockbackMultiplier);

            if (knockBackData.useAirBone || !_movement.IsForceCheckGround())
                StateChannel.SendEventMessage(EnemyStateEnum.AIRBONE);
            else
                StateChannel.SendEventMessage(EnemyStateEnum.HIT);
        }

        protected virtual bool CanApplyKnockback(KnockBackDataSO knockBackData, float knockbackMultiplier)
            => true;

        public override SoulType GetSoulType() => _soulType;

        public override bool TakeDamage(IDamageContext context)
        {
            _suppressHitState = _hitReactionGrade == EnemyHitReactionGrade.Unflinching
                                && context.AttackData?.attackType != AttackType.Power;

            KnockBackDataSO knockBackData = context.AttackData?.knockBackData;
            _deferHitReactionToKnockback = context is IKnockbackContext knockbackContext
                                            && CheckCanKnockback(knockBackData, knockbackContext.KnockbackMultiplier);

            _addonController?.HitAddonFeedback(ref context);

            if (IsDead || _healthModule.CanDamageable == false) // 시체일 때 공격을 맞긴 하지만 데미지 로직은 안한다
                return true;

            return base.TakeDamage(context); // 실질적 데미지 주는 부분
        }
        
        public BlackboardVariable<T> GetBlackboardVariable<T>(string key)
        {
            if (BtAgent.GetVariable(key, out BlackboardVariable<T> result))
            {
                return result;
            }
            return null;
        }
        
        public void SetGhostLayer(bool isGhost)
        {
            const string ghost = "Ghost";
            const string enemy = "Enemy";

            gameObject.layer = LayerMask.NameToLayer(isGhost ? ghost : enemy);
        }

        protected virtual void AfterTakeDamage()
        {
            if (_deferHitReactionToKnockback || _suppressHitState || _isHitImmune)
                return;

            var stateVar = GetBlackboardVariable<EnemyStateEnum>("CurrentState");

            if (stateVar.Value == EnemyStateEnum.AIRBONE)
                return;

            // Only stop for an accepted hit reaction; ignored hits must not cancel a boss rush.
            if (_movement.IsStatic)
                _movement.StopMovement();

            StateChannel.SendEventMessage(EnemyStateEnum.HIT);
        }
        
        public void KillEnemy()
        {
            DamageContext damageContext = new DamageContext(999999999, this, this, enemyDeadAttackData);
            TakeDamage(damageContext);
            
            // todo 죽음 시 이펙트 관련 구조 수정해야함
            // var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
            //     _deadEffectItem, transform.position, Quaternion.identity);
        }

        public void SuppressDeathSpawns() => IsDeathSpawnSuppressed = true;

        public void SetBattleManager(BattleManager manager) => BattleManager = manager;
        public void DisableCollider() => _colliderInstaller.DisableColliders();
        public abstract void DestroySelf();
        public void SetSpawner(EnemySpawnerSO spawner)
        {
            EnemySpawner?.CancelSpawn();
            EnemySpawner = spawner;
        }

        public void SetHitImmune(bool isHitImmune) => _isHitImmune = isHitImmune;
    }
}
