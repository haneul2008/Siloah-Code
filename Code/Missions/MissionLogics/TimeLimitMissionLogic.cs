using System;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class TimeLimitMissionLogic : MissionLogic
    {
        [SerializeField] private float timeLimit;

        private float _startTime;
        
        public override void StartMission()
        {
            ChangeState(MissionState.Success);
            _startTime = Time.time;
        }

        public override void UpdateMission()
        {
            if(State == MissionState.Fail) return;
            
            ChangeProgress();
            
            if (Time.time > _startTime + timeLimit)
            {
                ChangeState(MissionState.Fail);
            }
        }

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, timeLimit);

        public override string BindProgress(string baseDesc)
        {
            int currentTime = (int)Mathf.Clamp(timeLimit - _startTime, 0, timeLimit);
            return String.Format(baseDesc, currentTime);
        }

        public override bool TryComplete()
        {
            if(State == MissionState.Fail) return false;
            
            return true;
        }
    }
}