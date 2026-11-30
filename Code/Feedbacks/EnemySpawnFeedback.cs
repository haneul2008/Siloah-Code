using DependencyInjection.Runtime;
using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Entities.Modules;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks.Managers
{
    public class EnemySpawnFeedback : Feedback
    {
        [Inject] private EnemyManager _enemyManager;

        [SerializeField] private EnemyDataSO targetEnemyData;
        [SerializeField] private Vector3 spawnOffset;
        [SerializeField, Min(0f)] private float invincibilityDuration;
        [SerializeField, Min(1)] private int spawnCount = 1;
        
        public override void PlayFeedback()
        {
            for (int i = 0; i < spawnCount; i++)
            {
                EnemySpawnData spawnData = CreateSpawnData();
                
                NormalEnemy enemy = _enemyManager.SpawnEnemy(spawnData);
                
                enemy.GetModule<EntityMovement>().Jump();
                    
                enemy.SetIsInBattle(true);
                enemy.SetInvincible(invincibilityDuration);
            }
        }

        private EnemySpawnData CreateSpawnData()
        {
            EnemySpawnData spawnData = new EnemySpawnData
            {
                enemyData = targetEnemyData,
                spawnPos = transform.position + spawnOffset,
                spawnType = EnemySpawnType.Create
            };
            
            return spawnData;
        }

        public override void StopFeedback()
        {
            
        }
    }
}
