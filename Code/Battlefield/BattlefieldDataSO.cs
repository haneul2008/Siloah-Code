using System.Collections.Generic;
using System.Linq;
using Code.Enemies.Core;
using Code.Enemies.Core.Spawner;
using UnityEngine;
using Random = System.Random;

namespace Code.Battlefield
{
    [CreateAssetMenu(fileName = "BattlefieldDataSO", menuName = "SO/Battlefield/BattlefieldDataSO", order = 0)]
    public class BattlefieldDataSO : ScriptableObject
    {
        public bool isBossBattle;
        public List<EnemySpawnData> spawnDataList;
        public float spawnDuration;
        public List<EnemyExtraSpawnData> extraSpawnDataList;

        public bool TryGetExtraSpawnData(int idx, int cnt, out List<EnemySpawnData> datas)
        {
            datas = null;
            if (idx >= extraSpawnDataList.Count) return false;
            if (extraSpawnDataList[idx].needCnt != cnt) return false;
            
            Random rand = new Random();

            datas = extraSpawnDataList[idx].spawnDataList.OrderBy(x => rand.Next()).ToList();

            return true;
        }
    }
}