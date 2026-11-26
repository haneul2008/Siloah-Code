using System;
using Code.Enemies.Core;
using Code.Enemies.Core.Spawner;
using UnityEngine;

namespace Code.Enemies.Summon
{
    public class EnemySpawnSummonDataSO : EnemySummonDataSO
    {
        [Header("Enemy")] 
        public EnemyDataSO enemyData;
        public Vector3 enemyPosition;

        [HideInInspector] public EnemySpawnData enemySpawn;

        protected virtual void OnValidate()
        {
            enemySpawn.enemyData = enemyData;
            enemySpawn.spawnType = EnemySpawnType.GenerateWithOffset;
        }
    }
}