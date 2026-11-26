using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    [CreateAssetMenu(fileName = "EnemyCreateSpawnerSO", menuName = "SO/Enemy/Spawner/EnemyCreateSpawnerSO", order = 0)]
    public class EnemyCreateSpawnerSO : EnemySpawnerSO
    {
        public override void Spawn()
        {
            if (IsSpawnCancelled) return;
            base.Spawn();
            
            _enemy.transform.position = _spawnPos;
            
            _enemy.SetGhostLayer(false);
            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.SLEEP);
        }
    }
}
