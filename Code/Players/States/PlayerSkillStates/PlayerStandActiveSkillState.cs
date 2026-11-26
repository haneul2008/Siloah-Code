using System;
using Code.Entities;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States.PlayerSkillStates
{
    [Serializable]
    public class PlayerStandActiveSkillState : PlayerActiveSkillState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        public override void Enter()
        {
            base.Enter();
            
            Skill skill = _skillManagement.CurrentUseActiveSkill;
            skill.OnSkillEndEvent.AddListener(HandleSkillEnd);
            
            _movement.StopMovement();
            
            _player.PlayerInput.SetEnabled(false);
            _movement.SetUseGravity(false);
        }

        public override void Update()
        {
        }

        private void HandleSkillEnd(Skill skill)
        {
            skill.OnSkillEndEvent.RemoveListener(HandleSkillEnd);

            _player.ChangeState("IDLE");
        }

        public override void Exit()
        {
            base.Exit();
            
            _player.PlayerInput.SetEnabled(true);
            _movement.SetUseGravity(true);
        }
    }
}
