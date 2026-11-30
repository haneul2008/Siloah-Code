using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Entities;
using EventSystem;
using DependencyInjection.Runtime;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Battlefield
{
    [Provide(typeof(BattlefieldManager))]
    public class BattlefieldManager : MonoBehaviour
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
        private bool _isBattlefieldActive;
        private bool _isEndImmediately;
        private bool _isSpawningWave;
        private bool _isKillingAllEnemies;
        private int _combatVersion;

        private readonly Dictionary<NormalEnemy, object> _enemyRegistrations = new();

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
                    enemies.Add(_enemyManager.SpawnEnemy(spawnData));

                _battlefieldEnemyDict[battlefieldData] = enemies;
            }

            combatChannel.AddListener<AddEnemyBattlefieldEvent>(AddBattleEnemyHandle);
            combatChannel.AddListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void OnDestroy()
        {
            InvalidateCombatCallbacks();
            combatChannel.RemoveListener<AddEnemyBattlefieldEvent>(AddBattleEnemyHandle);
            combatChannel.RemoveListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void AddBattleEnemyHandle(AddEnemyBattlefieldEvent evt)
        {
            AddBattleEnemy(evt.enemy);
        }

        public void StartCombat(BattlefieldDataSO battlefieldData, Vector3 centerPos)
        {
            InvalidateCombatCallbacks();
            _waveCnt = 0;
            _currentBattlefieldData = battlefieldData;
            _battlefieldCenterPos = centerPos;
            _isBossStage = battlefieldData.isBossBattle;

            _currentBattlefieldEnemies = _battlefieldEnemyDict[battlefieldData];
            _currentBattlefieldEnemies.RemoveAll(enemy => enemy == null || enemy.IsDead);
            _isBattlefieldActive = true;
            _isEndImmediately = false;
            foreach (NormalEnemy enemy in _currentBattlefieldEnemies)
            {
                RegisterBattleEnemy(enemy);
            }

            var evt = CombatEvents.StartBattlefieldEvent
                .Initializer(battlefieldData, _currentBattlefieldEnemies);
            combatChannel.RaiseEvent(evt);

            if (_currentBattlefieldEnemies.Count == 0)
                EvaluateCombatProgress();
        }
        
        private async void HandleEnemyDead(Entity entity)
        {
            if (entity is not NormalEnemy enemy || !enemy.IsDead
                || !_enemyRegistrations.TryGetValue(enemy, out var registration))
                return;

            entity.OnDeadEvent.RemoveListener(HandleEnemyDead);
            if (!_isBattlefieldActive) return;

            int combatVersion = _combatVersion;
            await Awaitable.WaitForSecondsAsync(combatEndDelay);
            if (!IsCurrentCombat(combatVersion)
                || !_enemyRegistrations.TryGetValue(enemy, out var currentRegistration)
                || !ReferenceEquals(registration, currentRegistration)) return;

            RemoveBattleEnemy(enemy);
        }

        private void HandleEnemyDespawned(NormalEnemy enemy)
        {
            RemoveBattleEnemy(enemy);
        }

        private void RemoveBattleEnemy(NormalEnemy enemy)
        {
            if (!_enemyRegistrations.Remove(enemy)) return;

            enemy.OnDeadEvent.RemoveListener(HandleEnemyDead);
            enemy.OnDespawned -= HandleEnemyDespawned;

            if (!_currentBattlefieldEnemies.Remove(enemy)) return;
            EvaluateCombatProgress();
        }

        private void EvaluateCombatProgress()
        {
            // Pending spawns and a bulk kill must finish before another wave or combat end.
            if (!_isBattlefieldActive || _isSpawningWave || _isKillingAllEnemies) return;

            if (_isEndImmediately)
            {
                if (_currentBattlefieldEnemies.Count == 0)
                    EndCombat();
                return;
            }

            if (_currentBattlefieldData.TryGetExtraSpawnData(
                    _waveCnt, _currentBattlefieldEnemies.Count, out var extraSpawnData, out int nextWaveIndex))
            {
                _waveCnt = nextWaveIndex;

                _isSpawningWave = true;
                SpawnExtraEnemy(extraSpawnData, _currentBattlefieldData.spawnDuration, _combatVersion);
                return;  // 적 0마리 일 때 추가, 전투 종료 안되게 
            }

            if (_currentBattlefieldEnemies.Count == 0 && !_isBossStage)
            {
                EndCombat();
            }
        }

        private async void SpawnExtraEnemy(List<EnemySpawnData> extraSpawnDataList, float duration, int combatVersion)
        {
            try
            {
                foreach (var spawnData in extraSpawnDataList)
                {
                    if (!IsCurrentCombat(combatVersion) || _isEndImmediately) break;

                    SpawnDirection dir = _battlefieldCenterPos.x > spawnData.spawnPos.x ? SpawnDirection.Left : SpawnDirection.Right;
                    NormalEnemy enemy = _enemyManager.SpawnEnemy(spawnData, dir);
                    
                    combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
                    
                    await Awaitable.WaitForSecondsAsync(duration);
                }
            }
            finally
            {
                // An old wave must not unlock the wave running in the next battlefield.
                if (IsCurrentCombat(combatVersion))
                {
                    _isSpawningWave = false;
                    EvaluateCombatProgress();
                }
            }
        }
        
        public void KillAllBattleEnemies(bool isEndImmediately = false)
        {
            if (!_isBattlefieldActive || _currentBattlefieldEnemies == null || _isKillingAllEnemies) return;

            int combatVersion = _combatVersion;
            _isEndImmediately |= isEndImmediately;
            _isKillingAllEnemies = true;
            try
            {
                // Mark every target before death callbacks can run or return enemies to the pool.
                foreach (NormalEnemy enemy in _enemyRegistrations.Keys)
                {
                    if (enemy != null)
                        enemy.SuppressDeathSpawns();
                }

                if (_isEndImmediately)
                {
                    // Drain all registrations before ending combat.
                    while (IsCurrentCombat(combatVersion) && _currentBattlefieldEnemies.Count > 0)
                    {
                        NormalEnemy enemy = _currentBattlefieldEnemies[0];
                        if (enemy == null || !_enemyRegistrations.TryGetValue(enemy, out var registration))
                        {
                            _currentBattlefieldEnemies.RemoveAt(0);
                            continue;
                        }

                        enemy.ForceKillEnemy();
                        if (!IsCurrentCombat(combatVersion)) break;

                        if (_enemyRegistrations.TryGetValue(enemy, out var currentRegistration)
                            && ReferenceEquals(registration, currentRegistration))
                            RemoveBattleEnemy(enemy);
                    }
                }
                else
                {
                    var enemiesToKill = new List<KeyValuePair<NormalEnemy, object>>(_enemyRegistrations);
                    foreach (var entry in enemiesToKill)
                    {
                        if (!IsCurrentCombat(combatVersion)) break;

                        if (entry.Key != null
                            && _enemyRegistrations.TryGetValue(entry.Key, out var registration)
                            && ReferenceEquals(entry.Value, registration))
                            entry.Key.ForceKillEnemy();
                    }
                }
            }
            finally
            {
                if (IsCurrentCombat(combatVersion))
                {
                    _isKillingAllEnemies = false;
                    if (_isEndImmediately && _currentBattlefieldEnemies.Count == 0)
                        EndCombat();
                    else
                        EvaluateCombatProgress();
                }
            }
        }

        public void SetBattleFieldList(List<BattlefieldDataSO> list)
        {
            BattlefieldDataList = list;
        }

        public void AddBattleEnemy(NormalEnemy enemy)
        {
            if (!_isBattlefieldActive || enemy == null || enemy.IsDead
                || _currentBattlefieldEnemies.Contains(enemy)) return;

            if (!RegisterBattleEnemy(enemy)) return;
            _currentBattlefieldEnemies.Add(enemy);

            OnSpawnEnemyEvent?.Invoke(enemy);
        }

        private bool RegisterBattleEnemy(NormalEnemy enemy)
        {
            if (enemy == null || enemy.IsDead || !_enemyRegistrations.TryAdd(enemy, new object()))
                return false;

            enemy.SetIsInBattle(true);
            enemy.OnDeadEvent.AddListener(HandleEnemyDead);
            enemy.OnDespawned += HandleEnemyDespawned;
            return true;
        }

        private void ClearEnemyRegistrations()
        {
            foreach (var enemy in _enemyRegistrations.Keys)
            {
                if (enemy == null) continue;
                enemy.OnDeadEvent.RemoveListener(HandleEnemyDead);
                enemy.OnDespawned -= HandleEnemyDespawned;
            }

            _enemyRegistrations.Clear();
        }

        private void HandleCombatEnd(CombatEndEvent evt)
        {
            InvalidateCombatCallbacks();
        }

        private void EndCombat()
        {
            if (!_isBattlefieldActive) return;

            InvalidateCombatCallbacks();
            combatChannel.RaiseEvent(CombatEvents.CombatEndEvent);
        }

        private bool IsCurrentCombat(int combatVersion)
        {
            return this != null && _isBattlefieldActive && combatVersion == _combatVersion;
        }

        private void InvalidateCombatCallbacks()
        {
            // Old waits and late deaths must not operate on the next battlefield.
            _combatVersion++;
            _isBattlefieldActive = false;
            _isSpawningWave = false;
            _isKillingAllEnemies = false;
            ClearEnemyRegistrations();
        }

        [ContextMenu("Print current enemy count")]
        public void PrintCurrentEnemyCount() => print($"Current Enemy Count : {CurrentBattleFieldEnemies?.Count ?? 0}");
    }
}
