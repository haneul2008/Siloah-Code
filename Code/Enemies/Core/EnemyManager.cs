using System.Collections.Generic;
using System.Linq;
using Code.Battlefield;
using Code.Combat;
using Code.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using GondrLib.Dependencies;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Enemies.Core
{
    [Provide]
    public class EnemyManager : MonoSingleton<EnemyManager>, IDependencyProvider
    {
        [SerializeField] private List<EnemySpawnerSO> spawnerList;
        
        [SerializeField] private PoolItemSO enemyPoolItem;
        [SerializeField] private PoolManagerSO poolManager;
        
        [Inject] private BattleManager _battleManager;
        [Inject] private BattlefieldManager _battleFieldManager;
        
        private Dictionary<EnemySpawnType, EnemySpawnerSO> _spawnerDict;
        protected override void Awake()
        {
            base.Awake();
            _spawnerDict = spawnerList.ToDictionary(so => so.spawnType, so => so);
        }

        public NormalEnemy SpawnEnemy(EnemySpawnData spawnData, SpawnDirection dir = SpawnDirection.None)
        {
            PoolItemSO targetItem = spawnData.enemyData.targetItem;
            
            var enemy = poolManager.Pop(targetItem ?? enemyPoolItem) as NormalEnemy;
            
            enemy.gameObject.name = spawnData.enemyData.objName;
            EnemySpawnerSO spawner = _spawnerDict[spawnData.spawnType].Clone() as EnemySpawnerSO;
            spawner.SetSpawner(enemy, dir, spawnData.spawnPos);
            enemy.SetSpawner(spawner);
            enemy.SetUpData(spawnData.enemyData);
            enemy.SetBattleManager(_battleManager);

            if (spawnData.spawnType == EnemySpawnType.Create)
                _battleFieldManager.AddBattleEnemy(enemy);

            return enemy;
        }

#if UNITY_EDITOR
        [Header("Test")]
        [SerializeField] private EnemySpawnData testData;
        [SerializeField] private int testSpawnCount = 1;
        [ContextMenu("Spawn Test")]
        public void TestSpawnEnemy()
        {
            for (int i = 0; i < testSpawnCount; i++)
            {
                var enemy = SpawnEnemy(testData);
                enemy.SetIsInBattle(true);

            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(testData.spawnPos, 0.2f);
        }

        private void Update()
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                TestSpawnEnemy();
            }
        }
#endif
    }
}