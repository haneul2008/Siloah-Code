using Code.Enemies.Core.EnemyModules;
using Code.Enemies.Core.Spawner.SpawnItems;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Core.Spawner
{
    [CreateAssetMenu(fileName = "EnemyFallSpawnerSO", menuName = "SO/Enemy/Spawner/EnemyFallSpawnerSO", order = 0)]
    public class EnemyFallSpawnerSO : EnemySpawnerSO
    {
        [SerializeField] private float spawnYOffset = 8f;
        [SerializeField] private float gravityMulti = 1.3f;
        [SerializeField] private float randomOffset = 0.3f;
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO enemyFallExplosionPoolItem;
        [SerializeField] private LayerMask groundLayer;
        
        private readonly int _AirborneHash = Animator.StringToHash("AIR_BONE");

        public async override void Spawn()
        {
            base.Spawn();
            
            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.SPAWN);
            
            EnemyAnimator animator = _enemy.GetModule<EnemyAnimator>();
            EnemyRenderer renderer = _enemy.GetModule<EnemyRenderer>();
            EnemyMovement movement = _enemy.GetModule<EnemyMovement>();

            Vector3 offset = new Vector3(
                Random.Range(-randomOffset, randomOffset), 
                spawnYOffset,
                Random.Range(-randomOffset, randomOffset));

            Vector3 spawnPosition = _spawnPos + offset;
            _enemy.transform.position = spawnPosition;
            
            var explosionItem = poolManager.Pop(enemyFallExplosionPoolItem) as EnemyFallExplosionItem;

            if (explosionItem)
            {
                if (Physics.Raycast(spawnPosition, Vector3.down, out RaycastHit hit, spawnYOffset * 2, groundLayer))
                {
                    explosionItem.OnSpawn(hit.point);
                }
            }
            
            animator.SetParam(_AirborneHash, true);
            _enemy.SetGhostLayer(true);
            renderer.SetFacingRight(_spawnDirection == SpawnDirection.Left);
            movement.SetGravityMultiplier(gravityMulti);
            movement.SetUseGravity(true);

            while (!movement.IsGrounded)
            {
                await Awaitable.NextFrameAsync();
            }

            explosionItem?.Explosion(_enemy);
            explosionItem?.ReturnItem();
            
            movement.StopMovement();
            animator.SetParam(_AirborneHash, false);
            movement.SetGravityMultiplier();
            _enemy.SetGhostLayer(false);
            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.WAKEUP);
        }
    }
}