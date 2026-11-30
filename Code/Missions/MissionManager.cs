using DependencyInjection.Runtime.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.EventSystem;
using Code.Missions.MissionLogics;
using Code.RewardSystem.Datas;
using Code.Stages;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Missions
{
    public enum MissionState
    {
        Running,
        Success,
        Fail
    }
    
    [Provide(typeof(MissionManager))]
    public class MissionManager : MonoBehaviour
    {
        [Inject] private Injector _injector;

        private class MissionRuntimeContext
        {
            public StageDataSO StageData { get; }
            public MissionDataSO MissionData { get; }
            public bool WasAlreadyCompleted { get; }

            public MissionRuntimeContext(StageDataSO stageData, MissionDataSO missionData, bool wasAlreadyCompleted)
            {
                StageData = stageData;
                MissionData = missionData;
                WasAlreadyCompleted = wasAlreadyCompleted;
            }
        }

        public bool IsAllCompleted => _missionContexts.Count > 0 
                                      && _missionContexts.Keys.All(logic => logic.State == MissionState.Success);

        public IEnumerable<MissionLogic> MissionLogics => _missionContexts.Keys;
        
        [SerializeField] private GameEventChannelSO missionChannel;
        [SerializeField] private GameEventChannelSO rewardChannel;
        [SerializeField] private StageProgressSaveDataSO progressSaveData;
        
        private readonly Dictionary<MissionLogic, MissionRuntimeContext> _missionContexts = new Dictionary<MissionLogic, MissionRuntimeContext>();

        private void Awake()
        {
            missionChannel.AddListener<MissionActiveEvent>(HandleMissionActive);
            missionChannel.AddListener<MissionResultRequestEvent>(HandleMissionResultRequest);
        }

        private void OnDestroy()
        {
            missionChannel.RemoveListener<MissionActiveEvent>(HandleMissionActive);
            missionChannel.RemoveListener<MissionResultRequestEvent>(HandleMissionResultRequest);

            foreach (KeyValuePair<MissionLogic, MissionRuntimeContext> pair in _missionContexts)
            {
                if (pair.Value.WasAlreadyCompleted)
                    continue;

                pair.Key.OnMissionStateChange -= HandleMissionStateChange;
                pair.Key.OnMissionProgressChange -= HandleMissionProgressChange;
                pair.Key.Release();
            }

            _missionContexts.Clear();
        }

        private void Update()
        {
            foreach (KeyValuePair<MissionLogic, MissionRuntimeContext> pair in _missionContexts)
            {
                if (pair.Value.WasAlreadyCompleted)
                    continue;

                pair.Key.UpdateMission();
            }
        }

        private void HandleMissionActive(MissionActiveEvent evt)
        {
            if (evt.targetStage == null || evt.targetMission == null) return;

            MissionLogic logic = evt.targetMission.GetInstance();
            if (Injector.HasInjectableMembers(logic))
                _injector.CreateAndInject(logic);

            bool wasAlreadyCompleted = progressSaveData.IsMissionCompleted(evt.targetStage.ID, evt.targetMission.ID);
            MissionRuntimeContext context = new MissionRuntimeContext(evt.targetStage, evt.targetMission, wasAlreadyCompleted);

            _missionContexts.Add(logic, context);

            if (wasAlreadyCompleted)
            {
                logic.InitializeState(MissionState.Success);
                HandleMissionStateChange(logic, MissionState.Success);
                return;
            }

            logic.OnMissionStateChange += HandleMissionStateChange;
            logic.OnMissionProgressChange += HandleMissionProgressChange;
            logic.StartMission();
            HandleMissionProgressChange(logic);

            string objectiveDesc = evt.targetMission.GetObjectiveDescription(logic);
            missionChannel.RaiseEvent(MissionEvents.MissionObjectiveDescChangeEvent.Initializer(evt.targetMission, objectiveDesc));
        }

        private void HandleMissionStateChange(MissionLogic mission, MissionState state)
        {
            if (!_missionContexts.TryGetValue(mission, out MissionRuntimeContext context))
                return;
            
            missionChannel.RaiseEvent(MissionEvents.MissionStateChangeEvent.Initializer(context.MissionData, state));
        }

        private void HandleMissionResultRequest(MissionResultRequestEvent _)
        {
            foreach (KeyValuePair<MissionLogic, MissionRuntimeContext> pair in _missionContexts)
            {
                MissionLogic logic = pair.Key;
                MissionRuntimeContext context = pair.Value;

                MissionState result = GetResult(logic);
                logic.InitializeState(result);
                HandleMissionStateChange(logic, result);

                if (context.WasAlreadyCompleted == false)
                {
                    logic.OnMissionStateChange -= HandleMissionStateChange;
                    logic.OnMissionProgressChange -= HandleMissionProgressChange;
                    logic.Release();
                }

                if (result == MissionState.Success)
                {
                    progressSaveData.SaveMissionCompleted(context.StageData.ID, context.MissionData.ID);

                    if (context.WasAlreadyCompleted == false)
                        RequestReward(context.MissionData);
                }
            }
            
            _missionContexts.Clear();
        }

        private MissionState GetResult(MissionLogic logic)
        {
            if (logic.State == MissionState.Success || logic.State == MissionState.Fail)
                return logic.State;

            MissionState result = logic.TryComplete() ? MissionState.Success : MissionState.Fail;
            HandleMissionProgressChange(logic);

            return result;
        }

        private void RequestReward(MissionDataSO missionData)
        {
            RewardDataSO rewardData = missionData.rewardData;

            if (rewardData == null)
                return;

            rewardChannel.RaiseEvent(RewardEvents.RewardGrantRequestEvent.Initializer(rewardData));
        }

        private void HandleMissionProgressChange(MissionLogic logic)
        {
            MissionRuntimeContext runtimeContext = _missionContexts.GetValueOrDefault(logic);
            if (runtimeContext == null) return;

            string progressDesc = runtimeContext.MissionData.GetProgressDescription(logic);
            
            missionChannel.RaiseEvent(MissionEvents.MissionProgressChangeEvent.Initializer(runtimeContext.MissionData, progressDesc));
        }
    }
}
