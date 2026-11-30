using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using Code.Utility;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Summon.Spawners
{
    public class HolyGolemLightPillarSpawner : EnemySummon
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private PoolItemSO summonItem;
        [SerializeField] private int pillarCount;
        [SerializeField] private float pillarOffset;
        [SerializeField] private float spawnDelay;

        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);

            LightPillarSpawn();
        }

        private async void LightPillarSpawn()
        {
            try
            {
                float facingDir = EntityUtility.GetFacingDirection(_enemy).x;
                
                for (int i = 1; i <= pillarCount; i++)
                {
                    HolyGolemLightPillar summon = _poolManager.Pop<HolyGolemLightPillar>(summonItem);

                    float summonPosX = transform.position.x +
                                       i * pillarOffset * facingDir;
                    
                    Vector3 summonPos = new Vector3(summonPosX, transform.position.y, transform.position.z);

                    summon.transform.position = summonPos;
                    summon.SetEnemySummon(_enemy, _damageModule, _damageStat, _summonData);

                    await Awaitable.WaitForSecondsAsync(spawnDelay, destroyCancellationToken);
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
            
            Release();
        }
    }
}
