using Code.Combat.KnockBacks;
using Code.Enemies.Core.EnemyModules;
using Code.Entities.StatSystem;
using Code.Statuses;
using EventSystem;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.Core.BossSystem.Bosses
{
    public class JewelerBoss : Boss
    {
        [SerializeField] private Color angryColor;
        [SerializeField] private KnockBackDataSO deadKnockBackData;
        [SerializeField] private StatSO damageStat;

        private EnemyRenderer _enemyRenderer;
        private EnemyStatCompo _statCompo;
        
        public bool IsAngry { get; private set; }
        
        public UnityEvent OnBossDestroy;
        
        protected override void Awake()
        {
            base.Awake();

            _enemyRenderer = GetModule<EnemyRenderer>();
            _statCompo = GetModule<EnemyStatCompo>();
            
            CanKnockback = false;
        }

        protected override void AfterTakeDamage()
        {
            if (IsDead)
            {
                _battlefieldManager.KillAllBattleEnemies();
                CanKnockback = true;
            }
        }
        
        public override void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier)
        {
            if (!CheckCanKnockback(knockBackData, knockbackMultiplier)) return;
            
            base.KnockBack(deadKnockBackData, xDirection, knockbackMultiplier);
            StateChannel.SendEventMessage(EnemyStateEnum.AIRBONE);
        }
        
        public override void ApplyStatus(StatusPayLoad payLoad)
        {
            StatusDataSO statusData = StatusCompo.GetStatusData(payLoad.StatusType);
            if(statusData.stackType == StatusStackType.NonStackable) return;
            
            base.ApplyStatus(payLoad);
        }

        public override void DestroySelf()
        {
            base.DestroySelf();
            _enemyRenderer.gameObject.SetActive(false);
            OnBossDestroy?.Invoke();
            combatChannel.RaiseEvent(CombatEvents.CombatEndEvent);
        }

        public void ActiveAngry()
        {
            IsAngry = true;
            _enemyRenderer.Color = angryColor;
            _statCompo.AddModifier(damageStat, this, 50);
        }

        [BlackboardEnum]
        public enum JewelerPoint
        {
            LeftField,
            RightField,
            Platform,
        }
    }
}
