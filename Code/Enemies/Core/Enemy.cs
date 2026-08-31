using Code.Combat;
using Code.Combat.Attacks;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Enemies.Core.Colliders;
using Code.Enemies.Core.EnemyModules;
using Code.Enemies.Core.Spawner;
using Code.Entities;
using Code.Souls.Core;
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
        private EnemyDataSetter _dataSetter;
        private SoulType _soulType;
        protected bool IsKnockbackImmune { get; private set; }
        
        protected bool _isInitialized;
        
        public EnemyRenderer Renderer { get; private set; }
        public EnemySpawnerSO EnemySpawner { get; private set; }
        public StateChange StateChannel { get; private set; }
        public Transform AttackerTrm => transform;
        public BehaviorGraphAgent BtAgent { get; private set; }

        public override void Initialize()
        {
            if (_isInitialized) return;
            
            base.Initialize();
            
            BtAgent = GetComponent<BehaviorGraphAgent>();
            Renderer = GetModule<EnemyRenderer>();
            _dataSetter = GetModule<EnemyDataSetter>();
            _colliderInstaller = GetModule<EnemyColliderInstaller>();
            
            Debug.Assert(BtAgent != null, $"{gameObject.name} : BTAgent is null");
        }

        protected override void AfterInitialize()
        {
            if (_isInitialized) return;
            
            _isInitialized = true;
            
            base.AfterInitialize();
        }

        public virtual void SetUpData(EnemyDataSO enemyData)
        {
            Debug.Assert(_dataSetter != null, $"{gameObject.name} : DataSetter is null");
            Initialize();
            AfterInitialize();
            
            _dataSetter.SetEnemyData(enemyData);
            Renderer.visual.gameObject.SetActive(false);
            IsKnockbackImmune = enemyData.isKnockbackImmune;
            CanKnockback = !enemyData.isStatic;
            SetCombatData(enemyData.combatData);
            BtAgent.Graph = enemyData.btGraph;
            _soulType = enemyData.enemyType;
            
            BtAgent.Init();
            StateChannel = GetBlackboardVariable<StateChange>("StateChannel").Value;
        }
        
        protected override void HandleHitEvent(IDamageContext context, int finalDamage)
        {
            AfterTakeDamage();

            base.HandleHitEvent(context, finalDamage);
            GameEvent evt = FeedbackEvents.DamageTextFeedbackEvent.Initializer(
                finalDamage,
                transform.position,
                context.IsCritical,
                context.AttackData?.attackType == AttackType.Power,
                IsDead);
            FeedbackChannel.RaiseEvent(evt);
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

        public override SoulType GetSoulType() => _soulType;

        public override void TakeDamage(IDamageContext context)
        {
            if (IsDead == false) 
                base.TakeDamage(context); // 실질적 데미지 주는 부분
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
        { }
        
        public void KillEnemy()
        {
            DamageContext damageContext = new DamageContext(999999999, this, this, enemyDeadAttackData);
            TakeDamage(damageContext);
            
            // todo 죽음 시 이펙트 관련 구조 수정해야함
            // var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
            //     _deadEffectItem, transform.position, Quaternion.identity);
        }

        public void SetBattleManager(BattleManager manager) => BattleManager = manager;
        public void DisableCollider() => _colliderInstaller.DisableColliders();
        public abstract void DestroySelf();
        public void SetSpawner(EnemySpawnerSO spawner) => EnemySpawner = spawner;
    }
}
