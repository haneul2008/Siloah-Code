using System;
using System.Threading;
using Code.Enemies.Core.NormalEnemies;
using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    public abstract class EnemySpawnerSO : ScriptableObject, ICloneable
    {
        protected Enemy _enemy;
        protected SpawnDirection _spawnDirection;
        protected Vector3 _spawnPos;
        private CancellationTokenSource _spawnCancellation;
        private bool _isCancelled;

        protected bool IsSpawnCancelled => _isCancelled || _enemy == null || _enemy.IsDead
            || !ReferenceEquals(_enemy.EnemySpawner, this) || !_enemy.gameObject.activeInHierarchy;
        protected CancellationToken SpawnCancellationToken =>
            (_spawnCancellation ??= new CancellationTokenSource()).Token;
        
        public EnemySpawnType spawnType;

        public void SetSpawner(NormalEnemy enemy, SpawnDirection spawnDir, Vector3 spawnPos)
        {
            CancelSpawn();
            _enemy = enemy;
            _spawnDirection = spawnDir;
            _spawnPos = spawnPos;
            _isCancelled = false;
        }

        public void CancelSpawn()
        {
            _isCancelled = true;
            var cancellation = _spawnCancellation;
            _spawnCancellation = null;
            if (cancellation == null) return;
            try { cancellation.Cancel(); }
            finally { cancellation.Dispose(); }
        }

        public virtual void Spawn()
        {
            _enemy.Renderer.gameObject.SetActive(true);
        }
        
        public object Clone()
        {
            return Instantiate(this);
        }
    }
}
