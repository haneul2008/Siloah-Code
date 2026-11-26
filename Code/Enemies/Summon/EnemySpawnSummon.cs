using Code.Combat;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using UnityEngine;

namespace Code.Enemies.Summon
{
    public class EnemySpawnSummon : EnemySummon
    {
        protected EnemySpawnSummonDataSO EnemySpawnSummonData;
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            EnemySpawnSummonData = summonData as EnemySpawnSummonDataSO;
            
            Debug.Assert(EnemySpawnSummonData != null, "summonSpawnerData != null");
            
            EnemySpawnSummonData.enemySpawn.spawnPos = transform.position + EnemySpawnSummonData.enemyPosition;
        }
    }
}