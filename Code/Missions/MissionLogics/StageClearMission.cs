using System;
using Code.Stages;
using DependencyInjection.Runtime;
using EventSystem;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class StageClearMission : MissionLogic
    {
        [Inject] private StageActiveManagerSO stageActiveManager;
        [SerializeField] private StageDataSO targetStage;
        [SerializeField] private GameEventChannelSO stageChannel;

        private bool _isCleared;
        
        public override void StartMission()
        {
            StageDataSO currentStage = stageActiveManager.CurrentStage;

            if (currentStage != targetStage)
            {
                Debug.LogError($"Current stage is not target stage : {currentStage.DisplayName}");
                return;
            }
            
            stageChannel.AddListener<StageClearEvent>(HandleStageEnd);

            ChangeProgress();
        }

        public override void Release()
        {
            base.Release();

            stageChannel.RemoveListener<StageClearEvent>(HandleStageEnd);
        }

        private void HandleStageEnd(StageClearEvent _)
        {
            _isCleared = true;
            ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _isCleared;

        public override string BindObjectiveDesc(string baseDesc)
        {
            if (targetStage == null) return baseDesc;
            
            return String.Format(baseDesc, targetStage.DisplayName);
        }

        public override string BindProgress(string baseDesc) => string.Empty;
    }
}
