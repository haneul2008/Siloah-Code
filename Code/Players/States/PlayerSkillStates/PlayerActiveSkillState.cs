using System;
using Code.Entities;
using Code.Players.Modules;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States.PlayerSkillStates
{
    [Serializable]
    public class PlayerActiveSkillState : PlayerCanMoveState
    {
        protected PlayerSkillManagement _skillManagement;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _skillManagement = entity.GetModule<PlayerSkillManagement>();
            Debug.Assert(_skillManagement != null, "state variable: skill management is null");
        }
        
        public override void Enter()
        {
            if(!_skillManagement.CanUseCurrentSkill())
            {
                _skillManagement.CurrentUseActiveSkill.CancelSkill();
                _player.ChangeState("IDLE");
                
#if UNITY_EDITOR
                Debug.LogWarning("IStateChangeable에 Condition이 설정 안돼 있을 수 있음");
#endif
                return;
            }

            base.Enter();
            OnUseSkill();
        }
        
        protected virtual void OnUseSkill()
        {
            _movement.StopMovement();
            
            Skill currentSkill = _skillManagement.CurrentUseActiveSkill;
            Debug.Assert(currentSkill != null, "current skill is null");
            if (currentSkill == null) return;

            _skillManagement.TryUseSkill(currentSkill);
        }

        public override void Update()
        {
            base.Update();
            
            if(IsAnimationComplete())
                _player.ChangeState("IDLE");
        }
    }
}
