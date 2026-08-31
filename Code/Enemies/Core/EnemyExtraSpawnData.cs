using System;
using System.Collections.Generic;
using Code.Enemies.Core.Spawner;

namespace Code.Enemies.Core
{
    [Serializable]
    public struct EnemyExtraSpawnData
    {
        public int needCnt;
        public List<EnemySpawnData> spawnDataList;
    }
}