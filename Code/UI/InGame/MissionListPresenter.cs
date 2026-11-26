using System;
using System.Collections.Generic;
using Code.Missions;
using Code.Missions.MissionLogics;
using Code.Stages;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame
{
    public class MissionListPresenter<TMissionList, TMissionItem> : PresenterBase<MissionModel, TMissionList>
        where TMissionList : MissionList<TMissionItem>, new() where TMissionItem : MissionItem
    {
        [SerializeField] private StageProgressSaveDataSO progressSaveData;

        private StageDataSO _currentStageData;

        public override async UniTask Initialize(ModelBase m)
        {
            await base.Initialize(m);

            ApplyStageData();
        }

        public void SetStageData(StageDataSO stageData)
        {
            _currentStageData = stageData;
            ApplyStageData();
        }

        protected override void OnModelPropertyChanged(Enum propertyName, object newValue)
        {
            base.OnModelPropertyChanged(propertyName, newValue);

            if (propertyName is MissionUIProperty.CurrentStageData)
                _currentStageData = newValue as StageDataSO;

            if (propertyName is not MissionUIProperty.MissionStates &&
                propertyName is not MissionUIProperty.MissionObjectiveDescriptions &&
                propertyName is not MissionUIProperty.MissionProgressDescriptions &&
                propertyName is not MissionUIProperty.CurrentStageData)
            {
                return;
            }

            ApplyStageData();
        }

        private void ApplyStageData()
        {
            if (view == null)
                return;

            if (_currentStageData == null || _currentStageData.missions == null || _currentStageData.missions.Count == 0)
            {
                view.SetMissions(null).Forget();
                return;
            }

            view.SetMissions(new List<MissionViewData>(BuildMissionViews(_currentStageData))).Forget();
        }

        private IEnumerable<MissionViewData> BuildMissionViews(StageDataSO stageData)
        {
            if (stageData == null || stageData.missions == null)
                yield break;

            foreach (MissionDataSO mission in stageData.missions)
            {
                if (mission == null)
                    continue;

                MissionState? state = ResolveMissionState(mission);
                string objective = ResolveMissionObjective(mission);
                string progress = ResolveMissionProgress(mission);
                yield return new MissionViewData(mission, state ?? MissionState.Running, objective, progress);
            }
        }

        private MissionState? ResolveMissionState(MissionDataSO mission)
        {
            if (model == null || mission == null)
                return MissionState.Running;

            // Map previews must use the selected stage's saved progress. MissionDataSO
            // assets can be shared by multiple stages, so the runtime state dictionary
            // alone cannot identify completion for the selected stage.
            if (progressSaveData != null && _currentStageData != null)
            {
                return progressSaveData.IsMissionCompleted(_currentStageData.ID, mission.ID)
                    ? MissionState.Success
                    : MissionState.Running;
            }

            if (model.MissionStates != null && model.MissionStates.TryGetValue(mission, out MissionState state))
                return state;

            return MissionState.Running;
        }

        private string ResolveMissionProgress(MissionDataSO mission)
        {
            if (model == null || mission == null)
                return null;

            return model.MissionProgressDescriptions != null &&
                   model.MissionProgressDescriptions.TryGetValue(mission, out string progress)
                ? progress
                : null;
        }

        private string ResolveMissionObjective(MissionDataSO mission)
        {
            if (mission == null)
                return null;

            if (model != null &&
                model.MissionObjectiveDescriptions != null &&
                model.MissionObjectiveDescriptions.TryGetValue(mission, out string objective))
            {
                return objective;
            }

            MissionLogic logic = mission.GetInstance();
            return logic != null ? mission.GetObjectiveDescription(logic) : null;
        }
    }
}
