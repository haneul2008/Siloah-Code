using System;
using System.Collections.Generic;
using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Entities;
using EventSystem;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Battlefield
{
    [Provide]
    public class BattlefieldManager : MonoBehaviour, IDependencyProvider
    {
        public UnityEvent<Entity> OnSpawnEnemyEvent;
        
        [SerializeField] private List<BattlefieldDataSO> BattlefieldDataList;
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private float combatEndDelay = 1f;

        [Inject] private EnemyManager _enemyManager;

        private Dictionary<BattlefieldDataSO, List<NormalEnemy>> _battlefieldEnemyDict;
        private List<NormalEnemy> _currentBattlefieldEnemies;
        private BattlefieldDataSO _currentBattlefieldData;
        private Vector3 _battlefieldCenterPos;  // 적들 어느 방향에서 오는지 만들려고
        private int _waveCnt;
        private bool _isBossStage;

        public BattlefieldDataSO CurrentBattleFieldData => _currentBattlefieldData;
        public IReadOnlyList<NormalEnemy> CurrentBattleFieldEnemies => _currentBattlefieldEnemies;

        private void Awake()
        {
            _battlefieldEnemyDict = new Dictionary<BattlefieldDataSO, List<NormalEnemy>>();
        }

        private void Start()
        {
            foreach (var battlefieldData in BattlefieldDataList)
            {
                List<NormalEnemy> enemies = new List<NormalEnemy>();
                foreach (var spawnData in battlefieldData.spawnDataList)
                {
                    enemies.Add(_enemyManager.SpawnEnemy(spawnData));
                }
                
                _battlefieldEnemyDict[battlefieldData] = enemies;
            }
            
            combatChannel.AddListener<AddEnemyBattlefieldEvent>(AddBattleEnemyHandle);
        }

        private void OnDestroy()
        {
            combatChannel.RemoveListener<AddEnemyBattlefieldEvent>(AddBattleEnemyHandle);
        }

        private void AddBattleEnemyHandle(AddEnemyBattlefieldEvent evt)
        {
            AddBattleEnemy(evt.enemy);
        }

        public void StartCombat(BattlefieldDataSO battlefieldData, Vector3 centerPos)
        {
            _waveCnt = 0;
            _currentBattlefieldData = battlefieldData;
            _battlefieldCenterPos = centerPos;
            _isBossStage = battlefieldData.isBossBattle;
            
            _currentBattlefieldEnemies = _battlefieldEnemyDict[battlefieldData];
            foreach (NormalEnemy enemy in _currentBattlefieldEnemies)
            {
                enemy.SetIsInBattle(true);
                enemy.OnDeadEvent.AddListener(HandleEnemyDead);
            }

            var evt = CombatEvents.StartBattlefieldEvent
                .Initializer(battlefieldData, _currentBattlefieldEnemies);
            combatChannel.RaiseEvent(evt);
        }

        private async void HandleEnemyDead(Entity entity)
        {
            await Awaitable.WaitForSecondsAsync(combatEndDelay);
            
            // Debug.Log("적 죽음");
            _currentBattlefieldEnemies.Remove(entity as NormalEnemy);

            // 중간 투입체크 및 실제 투입 기능
            if (_currentBattlefieldData.TryGetExtraSpawnData(
                    _waveCnt, _currentBattlefieldEnemies.Count, out var extraSpawnData))
            {
                SpawnExtraEnemy(extraSpawnData, _currentBattlefieldData.spawnDuration);
                _waveCnt++;
                return;  // 적 0마리 일 때 추가, 전투 종료 안되게 
            }
            
            if (_currentBattlefieldEnemies.Count == 0 && _isBossStage == false)
            {
                combatChannel.RaiseEvent(CombatEvents.CombatEndEvent);  
            }
        }

        private async void SpawnExtraEnemy(List<EnemySpawnData> extraSpawnDataList, float duration)
        {
            foreach (var spawnData in extraSpawnDataList)
            {
                SpawnDirection dir = _battlefieldCenterPos.x > spawnData.spawnPos.x ? SpawnDirection.Left : SpawnDirection.Right;
                AddBattleEnemy(_enemyManager.SpawnEnemy(spawnData, dir));
                await Awaitable.WaitForSecondsAsync(duration);
            }
        }

        public void KillAllBattleEnemies()
        {
            // Debug.Log($"{_currentBattlefieldEnemies.Count} 마리");
            if (_currentBattlefieldEnemies.Count == 0) return;
            
            foreach (var enemy in _currentBattlefieldEnemies)
            {
                // Debug.Log(enemy.gameObject.name);
                enemy.KillEnemy();
            }
            
            Debug.Log("올 킬");
        }
        
        public void SetBattleFieldList(List<BattlefieldDataSO> list)
        {
            BattlefieldDataList = list;
        }

        public void AddBattleEnemy(NormalEnemy enemy)
        {
            enemy.SetIsInBattle(true);
            enemy.OnDeadEvent.AddListener(HandleEnemyDead);
            _currentBattlefieldEnemies.Add(enemy);
            
            OnSpawnEnemyEvent?.Invoke(enemy);
        }
    }
}