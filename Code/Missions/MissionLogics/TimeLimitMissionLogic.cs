using System;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class TimeLimitMissionLogic : MissionLogic
    {
        [SerializeField] private float timeLimit;

        private float _startTime;
        private int _lastProgressSecond;
        
        public override void StartMission()
        {
            _startTime = Time.time;
            _lastProgressSecond = 0;
        }

        public override void UpdateMission()
        {
            if(State == MissionState.Fail) return;
            
            float elapsed = Time.time - _startTime;
            int elapsedSecond = Mathf.FloorToInt(elapsed);
            bool isFail = Time.time > _startTime + timeLimit;

            if (elapsedSecond != _lastProgressSecond || isFail)
            {
                _lastProgressSecond = elapsedSecond;
                ChangeProgress();
            }

            if (isFail)
            {
                ChangeState(MissionState.Fail);
            }
        }

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, timeLimit);

        public override string BindProgress(string baseDesc)
        {
            int currentTime = Mathf.CeilToInt(Mathf.Clamp(timeLimit - (Time.time - _startTime), 0, timeLimit));
            return string.Format(baseDesc, currentTime);
        }

        public override bool TryComplete()
        {
            if(State == MissionState.Fail) return false;
            
            return true;
        }
    }
}
