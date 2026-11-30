using DependencyInjection.Runtime.Extensions;
using System.Collections.Generic;
using System.Linq;
using Code.Battlefield;
using Code.Combat;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using DependencyInjection.Runtime;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.InputSystem;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Core
{
    [Provide(typeof(EnemyManager))]
    public class EnemyManager : MonoBehaviour
    {
        [Inject] private Injector _injector;

        [SerializeField] private List<EnemySpawnerSO> spawnerList;
        
        [SerializeField] private PoolItemSO enemyPoolItem;
        [Inject] private PoolManagerMono _poolManager;
        
        [Inject] private BattlefieldManager _battleFieldManager;
        
        private Dictionary<EnemySpawnType, EnemySpawnerSO> _spawnerDict;
        private void Awake()
        {
            _spawnerDict = spawnerList.ToDictionary(so => so.spawnType, so => so);
        }

        public NormalEnemy SpawnEnemy(EnemySpawnData spawnData, SpawnDirection dir = SpawnDirection.None)
        {
            PoolItemSO targetItem = spawnData.enemyData.targetItem;
            
            NormalEnemy enemy = _poolManager.Pop<NormalEnemy>(targetItem ?? enemyPoolItem);
            
            enemy.gameObject.name = spawnData.enemyData.objName;
            EnemySpawnerSO spawner = Instantiate(_spawnerDict[spawnData.spawnType]);
            if (Injector.HasInjectableMembers(spawner))
                _injector.CreateAndInject(spawner);

            spawner.SetSpawner(enemy, dir, spawnData.spawnPos);
            enemy.SetSpawner(spawner);
            enemy.SetUpData(spawnData.enemyData);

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
            if (Keyboard.current?.pKey.wasPressedThisFrame == true)
            {
                TestSpawnEnemy();
            }
        }
#endif
    }
}
