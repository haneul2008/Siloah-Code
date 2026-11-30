using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Missions;
using Code.Missions.MissionLogics;
using Code.RewardSystem.Datas;
using Code.Stages;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.StageResult
{
    public class StageResultPresenter : PresenterBase<MissionModel, StageResultUI>
    {
        [Header("Data")]
        [Inject] private StageActiveManagerSO stageActiveManager;

        public bool HasPendingPresentation()
        {
            return model != null && model.HasPendingResultPresentation && ResolveStageData() != null;
        }

        public void ClearPendingPresentation()
        {
            if (model != null)
                model.HasPendingResultPresentation = false;
        }

        public async UniTask<bool> PlayPresentation()
        {
            StageDataSO clearedStage = ResolveStageData();
            if (view == null || clearedStage == null || model == null || model.HasPendingResultPresentation == false)
            {
                if (model != null)
                    model.HasPendingResultPresentation = false;
                return false;
            }

            model.HasPendingResultPresentation = false;
            model.CurrentStageData = clearedStage;
            model.CurrentStageMissions = NormalizeMissions(clearedStage.missions);
            view.SetStageData(clearedStage);
            view.SetMissions(BuildMissionViews(clearedStage));
            view.SetRewards(BuildRewardViews(clearedStage));
            return await view.PlayPresentation();
        }

        private List<MissionViewData> BuildMissionViews(StageDataSO stageData)
        {
            var result = new List<MissionViewData>();
            if (stageData == null || stageData.missions == null)
                return result;

            foreach (MissionDataSO mission in stageData.missions)
            {
                if (mission == null)
                    continue;

                MissionState? state = ResolveMissionState(mission);
                string objective = ResolveMissionObjective(mission);
                string progress = ResolveMissionProgress(mission);
                result.Add(new MissionViewData(mission, state ?? MissionState.Running, objective, progress));
            }

            return result;
        }

        private List<string> BuildRewardViews(StageDataSO stageData)
        {
            var result = new List<string>();
            if (stageData == null || stageData.missions == null)
                return result;

            foreach (MissionDataSO mission in stageData.missions)
            {
                if (mission == null || mission.rewardData == null)
                    continue;

                MissionState? state = ResolveMissionState(mission);

                if (state != MissionState.Success)
                    continue;

                string rewardText = ResolveRewardText(mission.rewardData);
                if (string.IsNullOrWhiteSpace(rewardText))
                    continue;

                result.Add(rewardText);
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

        private static string ResolveRewardText(RewardDataSO reward)
        {
            if (reward == null)
                return string.Empty;

            if (string.IsNullOrWhiteSpace(reward.DisplayName) == false)
                return reward.DisplayName;

            if (string.IsNullOrWhiteSpace(reward.Description) == false)
                return reward.Description;

            return reward.name;
        }
    }
}
