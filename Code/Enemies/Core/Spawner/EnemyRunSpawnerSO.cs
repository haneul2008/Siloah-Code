using System;
using Code.Enemies.Core.EnemyModules;
using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    [CreateAssetMenu(fileName = "EnemyRunSpawnerSO", menuName = "SO/Enemy/Spawner/EnemyRunSpawnerSO", order = 0)]
    public class EnemyRunSpawnerSO : EnemySpawnerSO
    {
        [SerializeField] private float backMoveOffset = 5f;
        [SerializeField] private float moveSpeedMulti = 1.3f;

        private readonly int _moveHash = Animator.StringToHash("MOVE");

        public async override void Spawn()
        {
            if (IsSpawnCancelled) return;
            var cancellationToken = SpawnCancellationToken;
            base.Spawn();

            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.SPAWN);
            float dir = _spawnDirection == SpawnDirection.Left ? -1 : 1;
            EnemyAnimator animator = _enemy.GetModule<EnemyAnimator>();
            EnemyRenderer renderer = _enemy.GetModule<EnemyRenderer>();
            EnemyMovement movement = _enemy.GetModule<EnemyMovement>();

            try
            {
                _enemy.transform.position = _spawnPos + new Vector3(backMoveOffset * dir, 0, 0);

                animator.SetParam(_moveHash, true);
                _enemy.SetGhostLayer(true);
                renderer.SetFacingRight(_spawnDirection == SpawnDirection.Left);
                movement.SetSpeedMultiplier(moveSpeedMulti);
                movement.SetMoveDirection(Vector2.left * dir);

                while (_spawnDirection == SpawnDirection.Left ? _enemy.transform.position.x < _spawnPos.x : _enemy.transform.position.x > _spawnPos.x)
                {
                    await Awaitable.NextFrameAsync(cancellationToken);
                    if (IsSpawnCancelled) return;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
            finally
            {
                if (_enemy != null && ReferenceEquals(_enemy.EnemySpawner, this))
                {
                    if (movement != null)
                    {
                        movement.StopMovement();
                        movement.SetSpeedMultiplier();
                    }
                    if (animator != null) animator.SetParam(_moveHash, false);
                    _enemy.SetGhostLayer(false);
                }
            }

            if (!IsSpawnCancelled)
                _enemy.StateChannel.SendEventMessage(EnemyStateEnum.SLEEP);
        }
    }
}
