using System;
using System.Collections.Generic;
using Code.Players;
using DependencyInjection.Runtime;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;
using Random = UnityEngine.Random;

namespace Code.Interactable.Destructibles
{
    public class ObjectDropInduceSpawner : MonoBehaviour
    {
        [SerializeField] private PoolItemSO[] summonItems;

        [SerializeField] private Vector3 spawnOffset;
        [SerializeField] private float minSpawnCoolTime = 0.1f;
        [SerializeField] private float maxSpawnCoolTime = 1.5f;
        [SerializeField] private Collider boundCollider;
        [SerializeField] private Transform parent;
        
        [Inject] private Player _player;
        [Inject] private PoolManagerMono _poolManager;
        
        private float _nextSpawnTime;

        private void SpawnProp(Vector3 targetPos)
        {
            Vector3 spawnPos = targetPos;
            spawnPos.x += Random.Range(-spawnOffset.x, spawnOffset.x);
            spawnPos.z += Random.Range(-spawnOffset.z, spawnOffset.z);
            spawnPos.y = boundCollider.bounds.max.y;
            
            spawnPos = boundCollider.ClosestPoint(spawnPos);

            PoolItemSO targetItem = summonItems[Random.Range(0, summonItems.Length)];
            FallingObstacle summon = _poolManager.Pop<FallingObstacle>(targetItem);
            
            summon.transform.position = spawnPos;
        }
        
        private void OnTriggerStay(Collider other)
        {
            if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;

            if (Time.time >= _nextSpawnTime)
            {
                _nextSpawnTime = Time.time + Random.Range(minSpawnCoolTime, maxSpawnCoolTime);
                
                SpawnProp(_player.transform.position);
            }
        }
    }
}