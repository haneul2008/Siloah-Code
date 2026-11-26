using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.EventSystem;
using Code.Missions;
using Code.Stages;
using Code.UI;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.Models
{
    public enum MissionUIProperty
    {
        CurrentStageData,
        CurrentStageMissions,
        ActiveMissions,
        MissionStates,
        MissionObjectiveDescriptions,
        MissionProgressDescriptions,
        HasPendingResultPresentation
    }

    public class MissionModel : ModelBase
    {
        [SerializeField] private GameEventChannelSO missionChannel;

        public StageDataSO CurrentStageData
        {
            get => GetProperty<StageDataSO>(MissionUIProperty.CurrentStageData);
            set => SetProperty(MissionUIProperty.CurrentStageData, value);
        }

        public List<MissionDataSO> CurrentStageMissions
        {
            get => GetProperty<List<MissionDataSO>>(MissionUIProperty.CurrentStageMissions);
            set => SetProperty(MissionUIProperty.CurrentStageMissions, value ?? new List<MissionDataSO>());
        }

        public List<MissionDataSO> ActiveMissions
        {
            get => GetProperty<List<MissionDataSO>>(MissionUIProperty.ActiveMissions);
            set => SetProperty(MissionUIProperty.ActiveMissions, value ?? new List<MissionDataSO>());
        }

        public Dictionary<MissionDataSO, MissionState> MissionStates
        {
            get => GetProperty<Dictionary<MissionDataSO, MissionState>>(MissionUIProperty.MissionStates);
            set => SetProperty(MissionUIProperty.MissionStates, value ?? new Dictionary<MissionDataSO, MissionState>());
        }

        public Dictionary<MissionDataSO, string> MissionObjectiveDescriptions
        {
            get => GetProperty<Dictionary<MissionDataSO, string>>(MissionUIProperty.MissionObjectiveDescriptions);
            set => SetProperty(MissionUIProperty.MissionObjectiveDescriptions, value ?? new Dictionary<MissionDataSO, string>());
        }

        public Dictionary<MissionDataSO, string> MissionProgressDescriptions
        {
            get => GetProperty<Dictionary<MissionDataSO, string>>(MissionUIProperty.MissionProgressDescriptions);
            set => SetProperty(MissionUIProperty.MissionProgressDescriptions, value ?? new Dictionary<MissionDataSO, string>());
        }

        public bool HasPendingResultPresentation
        {
            get => GetProperty<bool>(MissionUIProperty.HasPendingResultPresentation);
            set => SetProperty(MissionUIProperty.HasPendingResultPresentation, value);
        }

        protected override void Initialize()
        {
            base.Initialize();

            CurrentStageData = null;
            CurrentStageMissions = new List<MissionDataSO>();
            ActiveMissions = new List<MissionDataSO>();
            MissionStates = new Dictionary<MissionDataSO, MissionState>();
            MissionObjectiveDescriptions = new Dictionary<MissionDataSO, string>();
            MissionProgressDescriptions = new Dictionary<MissionDataSO, string>();
            HasPendingResultPresentation = false;

            if (missionChannel == null)
            {
                Debug.LogError($"{nameof(MissionModel)} requires a mission channel.", this);
                return;
            }

            missionChannel.AddListener<MissionActiveEvent>(HandleMissionActive);
            missionChannel.AddListener<MissionObjectiveDescChangeEvent>(HandleMissionObjectiveDescChange);
            missionChannel.AddListener<MissionStateChangeEvent>(HandleMissionStateChanged);
            missionChannel.AddListener<MissionProgressChangeEvent>(HandleMissionProgressChanged);
            missionChannel.AddListener<MissionResultRequestEvent>(HandleMissionResultRequested);
        }

        private void OnDestroy()
        {
            if (missionChannel == null)
                return;

            missionChannel.RemoveListener<MissionActiveEvent>(HandleMissionActive);
            missionChannel.RemoveListener<MissionObjectiveDescChangeEvent>(HandleMissionObjectiveDescChange);
            missionChannel.RemoveListener<MissionStateChangeEvent>(HandleMissionStateChanged);
            missionChannel.RemoveListener<MissionProgressChangeEvent>(HandleMissionProgressChanged);
            missionChannel.RemoveListener<MissionResultRequestEvent>(HandleMissionResultRequested);
        }

        private void HandleMissionActive(MissionActiveEvent evt)
        {
            if (evt?.targetMission == null)
                return;

            if (evt.targetStage != null)
            {
                CurrentStageData = evt.targetStage;
                CurrentStageMissions = NormalizeMissions(evt.targetStage.missions);
            }
            
            ActiveMissions = AppendUnique(ActiveMissions, evt.targetMission);
        }

        private void HandleMissionObjectiveDescChange(MissionObjectiveDescChangeEvent evt)
        {
            if (evt?.targetMission == null)
                return;

            MissionObjectiveDescriptions = string.IsNullOrEmpty(evt.objectiveDesc)
                ? RemoveDictionaryKey(MissionObjectiveDescriptions, evt.targetMission)
                : SetDictionaryValue(MissionObjectiveDescriptions, evt.targetMission, evt.objectiveDesc);
        }

        private void HandleMissionStateChanged(MissionStateChangeEvent evt)
        {
            if (evt?.targetMission == null)
                return;

            MissionStates = SetDictionaryValue(MissionStates, evt.targetMission, evt.state);
        }

        private void HandleMissionProgressChanged(MissionProgressChangeEvent evt)
        {
            if (evt?.targetMission == null)
                return;

            MissionProgressDescriptions = string.IsNullOrEmpty(evt.progressDesc)
                ? RemoveDictionaryKey(MissionProgressDescriptions, evt.targetMission)
                : SetDictionaryValue(MissionProgressDescriptions, evt.targetMission, evt.progressDesc);
        }

        private void HandleMissionResultRequested(MissionResultRequestEvent _)
        {
            HasPendingResultPresentation = true;
            ActiveMissions = new List<MissionDataSO>();
        }

        private static List<MissionDataSO> NormalizeMissions(IEnumerable<MissionDataSO> missions)
        {
            return missions?.Where(missionData => missionData != null).ToList() ?? new List<MissionDataSO>();
        }

        private static List<MissionDataSO> AppendUnique(List<MissionDataSO> source, MissionDataSO mission)
        {
            var result = source != null ? new List<MissionDataSO>(source) : new List<MissionDataSO>();
            if (mission != null && result.Contains(mission) == false)
                result.Add(mission);

            return result;
        }

        private static Dictionary<TK, TV> SetDictionaryValue<TK, TV>(Dictionary<TK, TV> source, TK key, TV value)
        {
            var result = source != null ? new Dictionary<TK, TV>(source) : new Dictionary<TK, TV>();
            result[key] = value;
            return result;
        }

        private static Dictionary<TK, TV> RemoveDictionaryKey<TK, TV>(Dictionary<TK, TV> source, TK key)
        {
            if (source == null || source.Count == 0)
                return new Dictionary<TK, TV>();

            var result = new Dictionary<TK, TV>(source);
            result.Remove(key);
            return result;
        }
    }
}
