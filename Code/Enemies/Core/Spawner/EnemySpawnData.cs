using GondrLib.ObjectPool.RunTime;
using System;
using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    [Serializable]
    public struct EnemySpawnData
    {
        public EnemyDataSO enemyData;
        public Vector3 spawnPos;
        public EnemySpawnType spawnType;
        public SpawnDirection dir;

        public void SetPosition(Vector3 spawnPos) => this.spawnPos = spawnPos;
    }
}