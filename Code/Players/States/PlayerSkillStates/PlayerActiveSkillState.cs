using Code.Entities;
using Code.Players.Modules;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States.PlayerSkillStates
{
    public class PlayerActiveSkillState : PlayerCanMoveState
    {
        protected readonly PlayerSkillManagement _skillManagement;
        
        public PlayerActiveSkillState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _skillManagement = entity.GetModule<PlayerSkillManagement>();
            Debug.Assert(_skillManagement != null, "state variable: skill management is null");
        }

        public override void Enter()
        {
            //여기서 스킬 사용 조건을 확인한다.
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
            
            if(_isTriggerCall)
                _player.ChangeState("IDLE");
        }
    }
}