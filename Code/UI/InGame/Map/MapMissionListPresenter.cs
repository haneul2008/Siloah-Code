using System;
using System.Collections.Generic;
using Code.Missions;
using Code.Stages;
using Code.UI;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.Map
{
    public class MapMissionListPresenter : PresenterBase<MissionModel, MapMissionList>
    {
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

            if (propertyName is not MissionUIProperty.MissionStates &&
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
                string progress = ResolveMissionProgress(mission);
                yield return new MissionViewData(mission, state ?? MissionState.Running, progress);
            }
        }

        private MissionState? ResolveMissionState(MissionDataSO mission)
        {
            if (model == null || mission == null)
                return MissionState.Running;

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
    }
}
