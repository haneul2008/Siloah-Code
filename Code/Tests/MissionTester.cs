using System;
using Code.Core.EventSystem;
using Code.Missions;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Tests
{
    public class MissionTester : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO missionChannel;
        [SerializeField] private bool isCompleted;
        
        [Inject] private MissionManager _missionManager;

        private void Update()
        {
            isCompleted = _missionManager.IsAllCompleted;
        }

        [ContextMenu("Request result")]
        public void RequestMissionResult()
        {
            missionChannel.RaiseEvent(MissionEvents.MissionResultRequestEvent);
        }
    }
}