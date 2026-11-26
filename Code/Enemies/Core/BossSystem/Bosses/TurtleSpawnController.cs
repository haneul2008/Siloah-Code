using Code.Battlefield;
using Code.Combat;
using Code.Entities;
using EventSystem;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Code.Enemies.Core.BossSystem.Bosses
{
    public class TurtleSpawnController : MonoBehaviour
    {
        [SerializeField] private List<Turtle> turtles;
        [SerializeField] private float targetHpRatio;
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private BattlefieldDataSO bossBattleFieldData;

        public Turtle CurrentTurtle => _turtleIdx >= 0 && _turtleIdx < turtles.Count ? turtles[_turtleIdx] : null;
        public bool IsLastTurtle => _turtleIdx >= turtles.Count - 1;

        private HealthModule _targetHealth;
        private int _turtleIdx;
        private int _deadCount;

        private void Awake()
        {
            combatChannel.AddListener<StartBattlefieldEvent>(HandleCombatStart);
        }

        private void OnDestroy()
        {
            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleCombatStart);

            foreach (Turtle turtle in turtles)
            {
                if (turtle == null) continue;

                turtle.OnHitEvent.RemoveListener(HandleTurtleHit);
                turtle.OnDeadEvent.RemoveListener(HandleTurtleDead);
            }
        }

        private void HandleCombatStart(StartBattlefieldEvent evt)
        {
            if (evt.currentFieldData != bossBattleFieldData) return;

            foreach(Turtle turtle in turtles)
                turtle.OnDeadEvent.AddListener(HandleTurtleDead);

            RefreshHitListener();
        }

        private void HandleTurtleHit(int _)
        {
            if (IsLastTurtle || _targetHealth == null) return;

            bool isSpawnNext = _targetHealth.CurrentHealth / (float)_targetHealth.MaxHealth < targetHpRatio;

            if (isSpawnNext)
                ActiveNextTurtle();
        }

        private void ActiveNextTurtle()
        {
            if (IsLastTurtle) return;

            CurrentTurtle.OnHitEvent.RemoveListener(HandleTurtleHit);
            _turtleIdx++;

            RefreshHitListener();
            CurrentTurtle.ActiveAI();
        }

        private void RefreshHitListener()
        {
            _targetHealth = null;
            if (IsLastTurtle) return;

            _targetHealth = CurrentTurtle.GetModule<HealthModule>();
            CurrentTurtle.OnHitEvent.AddListener(HandleTurtleHit);
        }

        private void HandleTurtleDead(Entity turtle)
        {
            turtle.OnHitEvent.RemoveListener(HandleTurtleHit);
            turtle.OnDeadEvent.RemoveListener(HandleTurtleDead);

            if (turtle == CurrentTurtle)
                _targetHealth = null;

            _deadCount++;

            if (_deadCount == turtles.Count)
                combatChannel.RaiseEvent(CombatEvents.CombatEndEvent);
            else
                ActiveNextTurtle();
        }
    }
}
