using System;
using Code.Core.EventSystem;
using Code.Souls.Core;
using EventSystem;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class SoulGainMission : MissionLogic
    {
        [SerializeField] private GameEventChannelSO soulChannel;
        [SerializeField] private ElementType targetSoulType;

        private bool _isGot;
        
        public override void StartMission()
        {
            soulChannel.AddListener<SoulGainEvent>(HandleSoulGain);
        }

        public override void Release()
        {
            base.Release();
            
            soulChannel.RemoveListener<SoulGainEvent>(HandleSoulGain);
        }

        private void HandleSoulGain(SoulGainEvent evt)
        {
            soulChannel.RemoveListener<SoulGainEvent>(HandleSoulGain);
            
            if(targetSoulType != evt.targetSoul.elementType) return;
            
            ChangeState(MissionState.Success);
            _isGot = true;
        }

        public override bool TryComplete() => _isGot;

        public override string BindObjectiveDesc(string baseDesc) => baseDesc;

        public override string BindProgress(string baseDesc) => string.Empty;
    }
}