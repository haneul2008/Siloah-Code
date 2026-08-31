using System;
using System.Collections.Generic;
using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Statuses;
using EventSystem;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class StatusMission : MissionLogic
    {
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private StatusDataSO targetStatus;
        [SerializeField] private int targetCount;

        private HashSet<StatusModule> _enemyStatusModules = new HashSet<StatusModule>();
        private int _currentCount;

        public override void StartMission()
        {
            _currentCount = 0;

            combatChannel.AddListener<StartBattlefieldEvent>(HandleCombatStart);
            combatChannel.AddListener<CombatEndEvent>(HandleCombatEnd);
        }

        public override void Release()
        {
            base.Release();

            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleCombatStart);
            combatChannel.RemoveListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void HandleCombatStart(StartBattlefieldEvent evt)
        {
            foreach (Enemy enemy in evt.spawnEnemies)
            {
                StatusModule statusModule = enemy.GetModule<StatusModule>();
                statusModule.OnStatusApply += HandleStatusApply;

                _enemyStatusModules.Add(statusModule);
            }
        }

        private void HandleCombatEnd(CombatEndEvent _)
        {
            foreach (StatusModule statusModule in _enemyStatusModules)
                statusModule.OnStatusApply -= HandleStatusApply;
            
            _enemyStatusModules.Clear();
        }
        
        private void HandleStatusApply(StatusType statusType)
        {
            if (targetStatus.statusType != statusType) return;

            _currentCount = Mathf.Clamp(_currentCount + 1, 0, targetCount);
            ChangeProgress();
            
            if (_currentCount >= targetCount)
                ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _currentCount >= targetCount;

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, targetStatus.DisplayName, targetCount);

        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _currentCount, targetCount);
    }
}