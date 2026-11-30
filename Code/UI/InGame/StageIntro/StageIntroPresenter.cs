using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using Code.Missions;
using Code.Missions.MissionLogics;
using Code.Stages;
using Code.UI;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.StageIntro
{
    public class StageIntroPresenter : PresenterBase<MissionModel, StageIntroUI>
    {
        [Inject] private StageActiveManagerSO stageActiveManager;

        public override async UniTask Initialize(ModelBase m)
        {
            await base.Initialize(m);
        }

        public async UniTask PlayPresentation()
        {
            if (view == null)
                return;

            StageDataSO stageData = ResolveStageData();
            if (stageData == null)
                return;

            if (model != null)
            {
                model.CurrentStageData = stageData;
                model.CurrentStageMissions = NormalizeMissions(stageData.missions);
            }

            view.SetStageData(stageData);
            view.SetMissions(BuildMissionViews(stageData));
            await view.PlayPresentation();
        }

        private List<MissionViewData> BuildMissionViews(StageDataSO stageData)
        {
            var result = new List<MissionViewData>();
            if (stageData == null)
                return result;

            List<MissionDataSO> stageMissions = NormalizeMissions(stageData.missions);
            for (int i = 0; i < stageMissions.Count; i++)
            {
                MissionDataSO mission = stageMissions[i];
                if (mission == null)
                    continue;

                MissionState? state = ResolveMissionState(mission);
                string objective = ResolveMissionObjective(mission);
                string progress = ResolveMissionProgress(mission);
                result.Add(new MissionViewData(mission, state ?? MissionState.Running, objective, progress));
            }

            return result;
        }

        private StageDataSO ResolveStageData()
        {
            if (stageActiveManager != null && stageActiveManager.LastStageData != null)
                return stageActiveManager.LastStageData;

            return model != null ? model.CurrentStageData : null;
        }

        private List<MissionDataSO> NormalizeMissions(IEnumerable<MissionDataSO> missions)
        {
            var result = new List<MissionDataSO>();
            if (missions == null)
                return result;

            foreach (MissionDataSO mission in missions)
            {
                if (mission != null)
                    result.Add(mission);
            }

            return result;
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
