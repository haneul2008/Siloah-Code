using System;
using Code.Interactable.Destructibles;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class DestructibleBreakMission : MissionLogic
    {
        [SerializeField] private int targetCnt;
        
        private int _currentCnt;
        
        public override void StartMission()
        {
            _currentCnt = 0;
            
            Destructible[] destructibles = GameObject.FindObjectsByType<Destructible>(FindObjectsSortMode.None);

            foreach (Destructible destructible in destructibles)
            {
                destructible.OnDeadEvent.AddListener(HandleDestructibleBreak);
            }
        }

        private void HandleDestructibleBreak(Destructible destructible)
        {
            destructible.OnDeadEvent.RemoveListener(HandleDestructibleBreak);
            
            _currentCnt = Mathf.Clamp(_currentCnt + 1, 0, targetCnt);
            ChangeProgress();
            
            if(_currentCnt >= targetCnt)
                ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _currentCnt >= targetCnt;

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, targetCnt);

        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _currentCnt, targetCnt);
    }
}