using System.Collections;
using System.Collections.Generic;
using Code.Core;
using Code.Enemies.Core;
using Code.Enemies.Structs;
using EventSystem;
using GondrLib.Dependencies;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Combat
{
    [Provide]
    public class BattleManager : MonoSingleton<BattleManager>, IDependencyProvider
    {
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField, Min(1)] private int maxSimultaneousAttackers = 3;
        [SerializeField] private float selectPercent = 65f; // 순회하면서 먼저 온 적이 공격하러 갈 경우 
        
        private LinkedList<Enemy> _passiveEnemies = new LinkedList<Enemy>();
        
        private List<TeleportPointData> _activeTeleportPoints = new List<TeleportPointData>();
        private List<TeleportPointData> _inactiveTeleportPoints = new List<TeleportPointData>();
        
        private readonly HashSet<Enemy> _attackSlots = new HashSet<Enemy>();
        private Coroutine _attackSlotUpdateCoroutine;
        public bool IsHavePatrolPoints => _activeTeleportPoints.Count > 0;
        public bool IsBattle { get; private set; }

        private void Start()
        {
            combatChannel.AddListener<CombatStartEvent>(HandleStartBattle);
            combatChannel.AddListener<CombatEndEvent>(HandleEndBattle);
        }

        private void OnDestroy()
        {
            combatChannel.RemoveListener<CombatStartEvent>(HandleStartBattle);
            combatChannel.RemoveListener<CombatEndEvent>(HandleEndBattle);
        }

        public void AddPassiveEnemy(Enemy enemy)
        {
            if (enemy == null || enemy.IsDead) return;

            _attackSlots.Remove(enemy);

            if (_passiveEnemies.Contains(enemy))
            {
                ScheduleAttackSlotUpdate();
                return;
            }
            
            _passiveEnemies.AddLast(enemy);

            // 같은 프레임에 대기열로 들어온 적들을 하나의 공격 그룹으로 선정한다.
            ScheduleAttackSlotUpdate();
        }

        public void RemovePassiveEnemy(Enemy enemy)
        {
            _passiveEnemies.Remove(enemy);
            _attackSlots.Remove(enemy);
            ScheduleAttackSlotUpdate();
        }

        public Vector3 GetRandomTeleportPoint(Enemy enemy)
        {
            if (_inactiveTeleportPoints.Count == 0)
            {
                Debug.Log("inactivePatrolPoints 더 이상 없음");
                return enemy.transform.position;
            }
            
            RemoveEnemyAtActiveTeleport(enemy);
            
            int randomIndex = Random.Range(0, _inactiveTeleportPoints.Count);
            
            TeleportPointData pointData = _inactiveTeleportPoints[randomIndex];
            pointData.enemy = enemy;

            _inactiveTeleportPoints.RemoveAt(randomIndex);
            _activeTeleportPoints.Add(pointData);
            
            return pointData.point;
        }
        
        public void RemoveEnemyAtActiveTeleport(Enemy enemy)
        {
            for (int i = _activeTeleportPoints.Count - 1; i >= 0; i--)
            {
                if (_activeTeleportPoints[i].enemy == enemy)
                {
                    TeleportPointData inactivePoint = _activeTeleportPoints[i];
                    inactivePoint.enemy = null;
                    _activeTeleportPoints.RemoveAt(i);
                    _inactiveTeleportPoints.Add(inactivePoint);
                }
            }
        }
        
        public void SetTeleportPoint(Transform[] teleportPoints)
        {
            _activeTeleportPoints.Clear();
            _inactiveTeleportPoints.Clear();
            
            foreach (var teleportPoint in teleportPoints)
            {
                _inactiveTeleportPoints.Add(new TeleportPointData(teleportPoint.position, null));
            }
        }

        private void ScheduleAttackSlotUpdate()
        {
            RemoveInvalidEnemies();
            if (_attackSlots.Count > 0 || _attackSlotUpdateCoroutine != null) return;

            _attackSlotUpdateCoroutine = StartCoroutine(UpdateAttackSlotsNextFrame());
        }

        private IEnumerator UpdateAttackSlotsNextFrame()
        {
            yield return null;
            _attackSlotUpdateCoroutine = null;

            RemoveInvalidEnemies();
            if (_attackSlots.Count > 0 || _passiveEnemies.Count == 0) yield break;

            int maxAttackers = Mathf.Min(maxSimultaneousAttackers, _passiveEnemies.Count);
            int attackCount = maxAttackers >= 2 ? Random.Range(1, maxAttackers + 1) : 1;

            for (int i = 0; i < attackCount; i++)
            {
                Enemy selectedEnemy = SelectPassiveEnemy();
                if (selectedEnemy == null) break;

                _passiveEnemies.Remove(selectedEnemy);
                _attackSlots.Add(selectedEnemy);
            }
        }

        private Enemy SelectPassiveEnemy()
        {
            foreach (Enemy enemy in _passiveEnemies)
            {
                if (Random.Range(0f, 100f) < selectPercent)
                    return enemy;
            }

            return _passiveEnemies.Last?.Value;
        }

        private void RemoveInvalidEnemies()
        {
            LinkedListNode<Enemy> node = _passiveEnemies.First;
            while (node != null)
            {
                LinkedListNode<Enemy> next = node.Next;
                if (node.Value == null || node.Value.IsDead)
                    _passiveEnemies.Remove(node);

                node = next;
            }

            _attackSlots.RemoveWhere(enemy => enemy == null || enemy.IsDead);
        }

        private void HandleStartBattle(CombatStartEvent evt)
        {
            ResetAttackSlots();
            IsBattle = true;
        }

        private void HandleEndBattle(CombatEndEvent evt)
        {
            _activeTeleportPoints.Clear();
            _inactiveTeleportPoints.Clear();
            ResetAttackSlots();
            IsBattle = false;
        }

        private void ResetAttackSlots()
        {
            if (_attackSlotUpdateCoroutine != null)
            {
                StopCoroutine(_attackSlotUpdateCoroutine);
                _attackSlotUpdateCoroutine = null;
            }

            _passiveEnemies.Clear();
            _attackSlots.Clear();
        }

        public bool CheckAttackSlotOccupant(Enemy enemy) => enemy != null && _attackSlots.Contains(enemy);
        public void SetIsBattle(bool isBattle) => IsBattle = isBattle;

    }
}
