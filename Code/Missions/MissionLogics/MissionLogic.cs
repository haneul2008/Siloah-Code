using System;
using EventSystem;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public abstract class MissionLogic : ICloneable
    {
        public MissionState State { get; private set; } 
            
        public event Action<MissionLogic, MissionState> OnMissionStateChange;
        public event Action<MissionLogic> OnMissionProgressChange;
        
        public abstract void StartMission();
        public abstract bool TryComplete();
        
        public virtual void UpdateMission() {}
        
        public virtual void Release() {}
        
        public void InitializeState(MissionState state)
        {
            State = state;
        }

        protected virtual void ChangeState(MissionState state)
        {
            State = state;
            OnMissionStateChange?.Invoke(this, state);
        }

        protected virtual void ChangeProgress() => OnMissionProgressChange?.Invoke(this);
        
        public object Clone() => MemberwiseClone();

        public abstract string BindObjectiveDesc(string baseDesc);
        public abstract string BindProgress(string baseDesc);
    }
}
