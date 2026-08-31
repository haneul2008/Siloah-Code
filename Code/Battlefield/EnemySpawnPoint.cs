using Code.Enemies.Core;
using Code.Enemies.Core.Spawner;
using UnityEngine;

namespace Code.Battlefield
{
    public class EnemySpawnPoint : MonoBehaviour
    {
        [field: SerializeField] public EnemySpawnType SpawnType { get; private set; }
        [field: SerializeField] public EnemyDataSO TargetEnemyData { get; private set; }
        public Transform SpawnPointTrm => transform;
    }
}