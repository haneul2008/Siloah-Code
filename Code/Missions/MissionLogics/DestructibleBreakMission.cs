using System;
using System.Collections.Generic;
using Code.Interactable.Destructibles;
using Code.Utility;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class DestructibleBreakMission : MissionLogic
    {
        [SerializeField, TypeSelector(typeof(Destructible), IncludeBaseType = true)] private string targetDestructibleType;
        [SerializeField] private int targetCnt;
        
        private int _currentCnt;
        
        public override void StartMission()
        {
            _currentCnt = 0;

            Type targetType = Type.GetType(targetDestructibleType);
            Debug.Assert(targetType != null, $"Target type is null : {targetDestructibleType}");
            
            Destructible[] destructibles = GameObject.FindObjectsByType<Destructible>(
                FindObjectsInactive.Include, FindObjectsSortMode.None);

            foreach (Destructible destructible in destructibles)
            {
                Type destructibleType = destructible.GetType();
                
                if (destructibleType != targetType && destructibleType.IsSubclassOf(targetType) == false) continue;
                
                // Persisted destruction is restored before missions start, without replaying death events.
                if (destructible.IsDead)
                    HandleDestructibleBreak(destructible);
                else if (destructible.isActiveAndEnabled)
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
