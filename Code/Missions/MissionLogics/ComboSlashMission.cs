using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Entities;
using Code.Players.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class ComboSlashMission : MissionLogic
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] private EntityFinderSO ownerFinder;
        [SerializeField] private SkillDataSO comboSlashData;
        [SerializeField] private int targetCombo;

        private PlayerSkillManagement _skillManagement;
        private bool _isSuccess;
        
        public override void StartMission()
        {
            _skillManagement = ownerFinder.Target.GetModule<PlayerSkillManagement>();
            _skillManagement.OnUseSkillEvent.AddListener(HandleUseSkill);
        }

        public override void Release()
        {
            base.Release();
            
            _skillManagement.OnUseSkillEvent.RemoveListener(HandleUseSkill);
        }

        private void HandleUseSkill(int comboCount)
        {
            SkillDataSO currentSkillData = _skillManagement.CurrentUseActiveSkill.SkillData;
            
            if (currentSkillData == comboSlashData && comboCount >= targetCombo)
            {
                _isSuccess = true;
                ChangeState(MissionState.Success);
                ChangeProgress();
                
                _skillManagement.OnUseSkillEvent.RemoveListener(HandleUseSkill);
            }
        }

        public override bool TryComplete() => _isSuccess;

        public override string BindObjectiveDesc(string baseDesc)
        {
            return string.Format(baseDesc, targetCombo, comboSlashData.DisplayName);
        }

        public override string BindProgress(string baseDesc)
        {
            int currentCombo = _comboManager.ComboCount;
            return string.Format(baseDesc, currentCombo, targetCombo);
        }
    }
}