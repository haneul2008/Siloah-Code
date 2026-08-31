using System;
using Code.Stages;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class StageClearMission : MissionLogic
    {
        [SerializeField] private StageActiveManagerSO stageActiveManager;
        
        private MoveStageTrigger _stageEndTrigger;

        private StageDataSO _currentStage;
        private bool _isCleared;
        
        public override void StartMission()
        {
            _currentStage = stageActiveManager.CurrentStage;
            
            _stageEndTrigger = GameObject.FindAnyObjectByType<MoveStageTrigger>();
            _stageEndTrigger.OnTriggerEnterEvent.AddListener(HandleStageEnd);

            ChangeProgress();
        }

        public override void Release()
        {
            base.Release();

            _stageEndTrigger.OnTriggerEnterEvent.RemoveListener(HandleStageEnd);
        }

        private void HandleStageEnd()
        {
            _isCleared = true;
            ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _isCleared;

        public override string BindObjectiveDesc(string baseDesc)
        {
            if (_currentStage == null) return baseDesc;
            
            return String.Format(baseDesc, _currentStage.DisplayName);
        }

        public override string BindProgress(string baseDesc) => string.Empty;
    }
}