using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using Code.Interactable.Destructibles;
using Code.Utility;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Summon.Spawners
{
    public class GolemFallingStoneSpawner : EnemySummon
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private PoolItemSO summonItem;
        [SerializeField] private int fallingStoneCount;
        [SerializeField] private float fallingStoneOffset;
        [SerializeField] private float spawnDelay;

        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);

            FallingStoneSpawn();
        }

        private async void FallingStoneSpawn()
        {
            try
            {
                float facingDir = EntityUtility.GetFacingDirection(_enemy).x;
                
                for (int i = 1; i <= fallingStoneCount; i++)
                {
                    FallingObstacle summon = _poolManager.Pop<FallingObstacle>(summonItem);

                    float summonPosX = transform.position.x +
                                       i * fallingStoneOffset * facingDir;
                    
                    Vector3 summonPos = new Vector3(summonPosX, transform.position.y + 3, transform.position.z + i * 0.2f);
                    summon.transform.position = summonPos;

                    await Awaitable.WaitForSecondsAsync(spawnDelay);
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
