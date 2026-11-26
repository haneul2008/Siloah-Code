using System;
using System.Collections.Generic;
using System.Linq;
using Code.Missions;
using Code.Missions.MissionLogics;
using Code.UI;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class MainHudMissionListPresenter : PresenterBase<MissionModel, MainHudMissionList>
    {
        public override async UniTask Initialize(ModelBase m)
        {
            await base.Initialize(m);

            RefreshMissionList();
        }

        protected override void OnModelPropertyChanged(Enum propertyName, object newValue)
        {
            base.OnModelPropertyChanged(propertyName, newValue);

            if (propertyName is not MissionUIProperty.ActiveMissions &&
                propertyName is not MissionUIProperty.MissionStates &&
                propertyName is not MissionUIProperty.MissionObjectiveDescriptions &&
                propertyName is not MissionUIProperty.MissionProgressDescriptions &&
                propertyName is not MissionUIProperty.CurrentStageData)
            {
                return;
            }

            RefreshMissionList();
        }

        private void RefreshMissionList()
        {
            if (view == null || model == null)
                return;

            view.SetMissions(BuildMissionViews(model.ActiveMissions, defaultToRunning: true));
        }

        private IEnumerable<MissionViewData> BuildMissionViews(
            IEnumerable<MissionDataSO> missions,
            bool defaultToRunning = false,
            bool playEffect = false)
        {
            if (missions == null)
                yield break;

            foreach (MissionDataSO mission in missions)
                yield return BuildMissionView(mission, defaultToRunning: defaultToRunning, playEffect: playEffect);
        }

        private MissionViewData BuildMissionView(
            MissionDataSO mission,
            MissionState? state = null,
            string objectiveDescription = null,
            string progressDescription = null,
            bool defaultToRunning = false,
            bool playEffect = false)
        {
            if (model == null || mission == null)
                return new MissionViewData(mission, defaultToRunning ? MissionState.Running : state, objectiveDescription, progressDescription, playEffect);

            MissionState? resolvedState = state ?? ResolveMissionState(mission, defaultToRunning);
            string resolvedObjective = objectiveDescription ?? ResolveMissionObjective(mission);
            string resolvedProgress = progressDescription ?? ResolveMissionProgress(mission);
            return new MissionViewData(mission, resolvedState ?? MissionState.Running, resolvedObjective, resolvedProgress, playEffect);
        }

        private MissionState? ResolveMissionState(MissionDataSO mission, bool defaultToRunning = false)
        {
            if (model == null || mission == null)
                return defaultToRunning ? MissionState.Running : null;

            if (model.MissionStates != null && model.MissionStates.TryGetValue(mission, out MissionState state))
                return state;

            return defaultToRunning ? MissionState.Running : null;
        }

        private string ResolveMissionProgress(MissionDataSO mission)
        {
            if (model == null || mission == null)
                return null;

            return model.MissionProgressDescriptions != null &&
                   model.MissionProgressDescriptions.TryGetValue(mission, out string progressDesc)
                ? progressDesc
                : null;
        }

        private string ResolveMissionObjective(MissionDataSO mission)
        {
            if (mission == null)
                return null;

            if (model != null &&
                model.MissionObjectiveDescriptions != null &&
                model.MissionObjectiveDescriptions.TryGetValue(mission, out string objectiveDesc))
            {
                return objectiveDesc;
            }

            MissionLogic logic = mission.GetInstance();
            return logic != null ? mission.GetObjectiveDescription(logic) : null;
        }
    }
}
