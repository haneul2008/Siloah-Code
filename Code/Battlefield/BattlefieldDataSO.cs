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
        public bool isLoop;
        
        public bool TryGetExtraSpawnData(int idx, int cnt, out List<EnemySpawnData> datas, out int nextWaveIndex)
        {
            datas = null;
            nextWaveIndex = idx;
            if (extraSpawnDataList == null || extraSpawnDataList.Count == 0 || idx < 0) return false;

            int waveCount = extraSpawnDataList.Count;
            if (idx >= waveCount)
            {
                if (!isLoop) return false;
                idx %= waveCount;
            }

            // Search at most one cycle, even when every looping wave is empty.
            for (int checkedCount = 0; checkedCount < waveCount; checkedCount++)
            {
                var wave = extraSpawnDataList[idx];
                if (wave.spawnDataList != null && wave.spawnDataList.Count > 0)
                {
                    // Keep the next non-empty wave's remaining-enemy threshold.
                    if (cnt > wave.needCnt) return false;

                    Random rand = new Random();
                    datas = wave.spawnDataList.OrderBy(x => rand.Next()).ToList();
                    nextWaveIndex = isLoop ? (idx + 1) % waveCount : idx + 1;
                    return true;
                }

                idx++;
                if (idx >= waveCount)
                {
                    if (!isLoop) return false;
                    idx = 0;
                }
            }

            return false;
        }
    }
}
