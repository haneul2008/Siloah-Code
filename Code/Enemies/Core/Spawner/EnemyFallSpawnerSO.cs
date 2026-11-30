using DependencyInjection.Runtime;
using System;
using Code.Enemies.Core.EnemyModules;
using Code.Enemies.Core.Spawner.SpawnItems;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Random = UnityEngine.Random;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Core.Spawner
{
    [CreateAssetMenu(fileName = "EnemyFallSpawnerSO", menuName = "SO/Enemy/Spawner/EnemyFallSpawnerSO", order = 0)]
    public class EnemyFallSpawnerSO : EnemySpawnerSO
    {
        [SerializeField] private float spawnYOffset = 8f;
        [SerializeField] private float gravityMulti = 1.3f;
        [SerializeField] private float randomOffset = 0.3f;
        [Inject] private PoolManagerMono _poolManager;
        [SerializeField] private PoolItemSO enemyFallExplosionPoolItem;
        [SerializeField] private LayerMask groundLayer;

        private readonly int _SpawnFallHash = Animator.StringToHash("SPAWN_FALL");

        public async override void Spawn()
        {
            if (IsSpawnCancelled) return;
            var cancellationToken = SpawnCancellationToken;
            base.Spawn();

            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.SPAWN);

            EnemyAnimator animator = _enemy.GetModule<EnemyAnimator>();
            EnemyRenderer renderer = _enemy.GetModule<EnemyRenderer>();
            EnemyMovement movement = _enemy.GetModule<EnemyMovement>();

            EnemyFallExplosionItem explosionItem = null;
            try
            {
                Vector3 offset = new Vector3(
                    Random.Range(-randomOffset, randomOffset),
                    spawnYOffset,
                    Random.Range(-randomOffset, randomOffset));

                Vector3 spawnPosition = _spawnPos + offset;
                movement.WarpTo(spawnPosition);

                explosionItem = _poolManager.Pop<EnemyFallExplosionItem>(enemyFallExplosionPoolItem);

                if (explosionItem)
                {
                    if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, spawnYOffset * 2, groundLayer))
                    {
                        explosionItem.OnSpawn(hit.point);
                    }
                }

                animator.SetParam(_SpawnFallHash, true);
                _enemy.SetGhostLayer(true);
                renderer.SetFacingRight(_spawnDirection == SpawnDirection.Left);
                movement.SetGravityMultiplier(this, gravityMulti - 1f);
                movement.SetUseGravity(true);
                movement.IsForceCheckGround();

                while (!movement.IsGrounded)
                {
                    await Awaitable.NextFrameAsync(cancellationToken);
                    if (IsSpawnCancelled) return;
                }

                if (IsSpawnCancelled) return;
                explosionItem?.Explosion(_enemy);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
            finally
            {
                if (explosionItem != null) explosionItem.ReturnItem();
                // A resumed old spawn must never alter an enemy already reused by the pool.
                if (_enemy != null && ReferenceEquals(_enemy.EnemySpawner, this))
                {
                    if (movement != null)
                    {
                        movement.StopMovement();
                        movement.RemoveGravityMuliplier(this);
                    }
                    if (animator != null) animator.SetParam(_SpawnFallHash, false);
                    _enemy.SetGhostLayer(false);
                }
            }

            if (!IsSpawnCancelled)
                _enemy.StateChannel.SendEventMessage(EnemyStateEnum.WAKEUP);
        }
    }
}
