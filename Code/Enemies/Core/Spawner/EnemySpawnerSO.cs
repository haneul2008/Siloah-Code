using System;
using Code.Enemies.Core.NormalEnemies;
using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    public abstract class EnemySpawnerSO : ScriptableObject, ICloneable
    {
        protected Enemy _enemy;
        protected SpawnDirection _spawnDirection;
        protected Vector3 _spawnPos;
        
        public EnemySpawnType spawnType;

        public void SetSpawner(NormalEnemy enemy, SpawnDirection spawnDir, Vector3 spawnPos)
        {
            _enemy = enemy;
            _spawnDirection = spawnDir;
            _spawnPos = spawnPos;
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