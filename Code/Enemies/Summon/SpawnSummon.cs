using Code.Combat;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using UnityEngine;

namespace Code.Enemies.Summon
{
    public class SpawnSummon : EnemySummon
    {
        protected SpawnSummonDataSO spawnSummonData;
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            spawnSummonData = summonData as SpawnSummonDataSO;
            
            Debug.Assert(spawnSummonData != null, "summonSpawnerData != null");
            
            spawnSummonData.enemySpawn.spawnPos = transform.position + spawnSummonData.enemyPosition;
        }
    }
}