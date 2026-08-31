using System;
using Code.Entities;
using Code.Players.Modules;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class SkillUseMission : MissionLogic
    {
        [SerializeField] private EntityFinderSO ownerFinder;
        [SerializeField] private int targetCount;

        private PlayerSkillManagement _skillManagement;
        private int _useCount;
        
        public override void StartMission()
        {
            _useCount = 0;

            _skillManagement ??= ownerFinder.Target.GetModule<PlayerSkillManagement>();
            _skillManagement.OnUseSkillEvent.AddListener(HandleUseSkill);
        }

        public override void Release()
        {
            base.Release();
            
            _skillManagement.OnUseSkillEvent.RemoveListener(HandleUseSkill);
        }

        private void HandleUseSkill(int _)
        {
            _useCount = Mathf.Clamp(_useCount + 1, 0, targetCount);
            ChangeProgress();
            
            if(_useCount >= targetCount)
                ChangeState(MissionState.Success);
        }

        public override bool TryComplete() => _useCount >= targetCount;

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, targetCount);
        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _useCount, targetCount);
    }
}