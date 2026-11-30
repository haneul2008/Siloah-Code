using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Enemies.Core;
using Code.Enemies.Core.EnemyModules;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Enemies.Summon.Projectiles;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Spawners
{
    public class FrogEggSpawner : EnemySummon
    {
        [Inject] private EnemyManager _enemyManager;

        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private int spawnCount;
        [SerializeField] private int spawnDelay;

        private FrogEggSpawnerDataSO _frogEggData;
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            _frogEggData = summonData as FrogEggSpawnerDataSO; 
            
            Debug.Assert(_frogEggData != null, "summonSpawnerData != null");
            SpawnSummon();
        }

        private async void SpawnSummon()
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(spawnDelay);

                for (int i = 0; i < spawnCount; i++)
                {
                    EnemySpawnData spawnData = _frogEggData.enemySpawn;
                    spawnData.spawnPos = transform.position;
                    NormalEnemy enemy = _enemyManager.SpawnEnemy(spawnData);
                    if (enemy == null) continue;
                    enemy.SetIsInBattle(true);
                    combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
                    _enemy.GetModule<EnemySoundController>()?.PlaySpawnSound();
                }
                
                Release();
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}
