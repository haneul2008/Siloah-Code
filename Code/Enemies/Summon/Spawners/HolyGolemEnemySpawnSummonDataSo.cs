using Ami.BroAudio;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Summon.Spawners
{
    [CreateAssetMenu(fileName = "HolyGolemSpawnSummonDataSO", menuName = "SO/Enemy/Summon/Spawn/HolyGolemSpawnSummonDataSO", order = 0)]
    public class HolyGolemEnemySpawnSummonDataSo : EnemySpawnSummonDataSO
    {
        [Header("Delay")] 
        public float spawnDelay;
        
        [Header("Effect")]
        public PoolItemSO effectPoolItem;
        public Vector3 effectPosition;
        
        [Header("Sound")]
        public SoundID soundId;
    }
}