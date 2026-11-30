using System;
using Code.Players.States.PlayerSkillStates;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerChargingState : PlayerCanUseSkillState
    {
        [SerializeField] private PropertyDataSO chargingEndProperty;
        
        public override void Update()
        {
            base.Update();
            
            if(IsAnimationComplete()) 
                _player.ChangeState("IDLE");
        }

        protected override void UseActiveSkill(SkillKeyType keyType, bool isPressed = true)
        {
            if (isPressed) return;
            if (keyType == SkillKeyType.PASSIVE_SKILL
                || keyType == SkillKeyType.SWITCH_PASSIVE_SKILL
                || SkillKeyType.SKILL_END == keyType)
                return;

            var skill = _skillManagement.GetEquipSkill<Skill>(keyType);
            if (skill is IChargeable { IsCharging: true } chargeable)
            {
                _skillManagement.TryUseSkill(skill);
                chargeable.ReleaseCharging();
                _entityAnimator.SetParam(chargingEndProperty);
            }
        }
    }
}
