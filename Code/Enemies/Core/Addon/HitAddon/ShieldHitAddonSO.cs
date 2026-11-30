using DependencyInjection.Runtime;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Effects;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Souls.Core;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Core.Addon.HitAddon
{
    [CreateAssetMenu(fileName = "ShieldHitAddonSO", menuName = "SO/Enemy/Addon/ShieldHitAddonSO")]
    public class ShieldHitAddonSO : EnemyHitAddonSO
    {
        [Inject] private EnemyManager _enemyManager;

        [SerializeField] private EnemyDataSO shieldBabyData;
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] protected GameEventChannelSO feedbackChannel;
        
        [SerializeField] private KnockBackDataSO knockBackData;
        [SerializeField] private PoolItemSO shieldBreakEffectItem;
        
        public override void UpdateAddon()
        {
            
        }

        public override void Deactivate()
        {
            if (!_owner.IsDeathSpawnSuppressed)
                SpawnShieldBaby();
            _owner.DestroySelf();
        }

        public override void HitFeedback(ref IDamageContext context)
        {
            /*SoulType ownerSoulType = _owner.GetSoulType();
            if (context is DamageContext damageContext)
            {
                SoulType attackSoulType = damageContext.AttackerSoulType;
                
                Debug.Log(ownerSoulType);
                Debug.Log(attackSoulType);
                if (ownerSoulType != attackSoulType && attackSoulType != SoulType.HYBRID) // 공격 타입과 방패 타입이 다르면 데미지 무시
                {
                    damageContext.BaseDamage = 0;
                    damageContext.DamageAdder = 0;
                    damageContext.DamageMultiplier = 1;
                }
            }*/
        }

        private void SpawnShieldBaby()
        {
            EnemySpawnData spawnData = new EnemySpawnData
            {
                enemyData = shieldBabyData,
                spawnPos = _owner.transform.position,
                spawnType = EnemySpawnType.Create
            };
            NormalEnemy enemy = _enemyManager.SpawnEnemy(spawnData);
            combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
            
            var effectEvt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                shieldBreakEffectItem,
                _owner.transform.position,
                Quaternion.identity, 
                Vector3.one * 0.2f);
            feedbackChannel.RaiseEvent(effectEvt);
            
            // enemy.SetGhostLayer(true);
            // Debug.Log("적 레이어 변경");
            
            int knockBackXDir = (Random.Range(0, 2) * 2) - 1;
            enemy.KnockBack(knockBackData, knockBackXDir, 1);
        }
    }
}
