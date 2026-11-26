using System;
using Code.Entities;
using Code.Players.Modules;
using Code.Skills.ActiveSkills.WaterSouls.WaveSkills;
using Code.Skills.Core;
using Code.Utility;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States.PlayerSkillStates
{
    [Serializable]
    public class PlayerWaveState : PlayerStandActiveSkillState
    {
        private WaveSkillDataSO _waveSkillData;
        private float _waveSpeed;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        public override void Enter()
        {
            base.Enter();

            _waveSkillData = _skillManagement.CurrentUseActiveSkill.SkillData as WaveSkillDataSO;
            Debug.Assert(_waveSkillData != null, $"{_skillManagement.CurrentUseActiveSkill} is not wave skill");
            
            Vector3 dir = EntityUtility.GetFacingDirection(_entity);
            _movement.SetMoveDirection(dir);
            _movement.SetSpeedMultiplier(_waveSkillData.waveSpeed);
        }

        public override void Exit()
        {
            base.Exit();
            
            _movement.SetSpeedMultiplier();
        }
    }
}