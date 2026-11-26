using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    [CreateAssetMenu(fileName = "EnemyCreateOffsetSpawnerSO", menuName = "SO/Enemy/Spawner/EnemyCreateOffsetSpawnerSO", order = 0)]
    public class EnemyCreateOffsetSpawnerSO : EnemySpawnerSO
    {
        [SerializeField] private float randomOffset = 0.3f;

        public override void Spawn()
        {
            if (IsSpawnCancelled) return;
            base.Spawn();
            
            Vector3 offset = new Vector3(
                Random.Range(-randomOffset, randomOffset), 0,
                Random.Range(-randomOffset, randomOffset));
            _enemy.transform.position = _spawnPos + offset;
            
            _enemy.SetGhostLayer(false);
            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.SLEEP);
        }
    }
}
