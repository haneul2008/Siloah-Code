using System;
using Code.Battlefield;
using EventSystem;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class TargetBattlefieldDefeatMission : MissionLogic
    {
        [SerializeField] private BattlefieldDataSO bossBattlefieldData;
        [SerializeField] private GameEventChannelSO combatChannel;

        private bool _isDefeated;
        
        public override void StartMission()
        {
            combatChannel.AddListener<StartBattlefieldEvent>(HandleBattlefieldStart);
        }

        public override void Release()
        {
            base.Release();
            
            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleBattlefieldStart);
            combatChannel.RemoveListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void HandleBattlefieldStart(StartBattlefieldEvent evt)
        {
            if(evt.currentFieldData != bossBattlefieldData) return;
            
            combatChannel.AddListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void HandleCombatEnd(CombatEndEvent evt)
        {
            _isDefeated = true;
            ChangeState(MissionState.Success);
            combatChannel.RemoveListener<CombatEndEvent>(HandleCombatEnd);
        }

        public override bool TryComplete() => _isDefeated;

        public override string BindObjectiveDesc(string baseDesc) => baseDesc;

        public override string BindProgress(string baseDesc) => string.Empty;
    }
}