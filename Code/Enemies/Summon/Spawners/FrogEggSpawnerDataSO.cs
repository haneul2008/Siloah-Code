using Ami.BroAudio;
using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Enemies.Core;
using Code.Enemies.Core.Spawner;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Summon.Projectiles
{
    [CreateAssetMenu(fileName = "FrogEggSpawner", menuName = "SO/Enemy/Summon/Frog/FrogEggSpawner", order = 0)]
    public class FrogEggSpawnerDataSO : EnemySummonDataSO
    {
        public EnemySpawnData enemySpawn;
    }
}