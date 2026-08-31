using Code.Effects;
using Code.Entities;
using Code.Haptic;
using Code.Players.AttackSystem;
using Code.Players.Modules;
using Code.Skills.Core;
using Code.Skills.PlayerSkills.DashSkills;
using Code.Utility.Properties;
using Lofelt.NiceVibrations;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerDashState : PlayerCanPreInputState
    {
        private PlayerSkillManagement _skillManagement;
        private PlayerAttackComponent _attackComponent;
        private DashSkill _targetDashSkill;

        private bool _isJumpPressed;
        private bool _isAttackPressed;

        public PlayerDashState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _skillManagement = entity.GetModule<PlayerSkillManagement>();
            _attackComponent = entity.GetModule<PlayerAttackComponent>();
            
            Debug.Assert(_skillManagement != null, "state variable: skill management is not found");
            Debug.Assert(_attackComponent != null, "state variable: player attack component is not found");
        }

        public override void Enter()
        {
            base.Enter();

            _targetDashSkill = _skillManagement.GetEquipSkill<DashSkill>(SkillKeyType.DASH);
            Debug.Assert(_targetDashSkill != null, "state variable: target dash skill is null");

            _isJumpPressed = false;
            _isAttackPressed = false;
            
            _player.PlayerInput.OnJumpPressed += HandleJumpPressed;
            _player.PlayerInput.OnAttackPressed += HandleAttackPressed;
            
            _targetDashSkill.OnSkillEndEvent.AddListener(HandleDashComplete);

            Move();
            
            if (!_targetDashSkill.UseSkill())
            {
                _player.ChangeState("IDLE");
            }
        }

        private void HandleAttackPressed()
        {
            _preInputModule.ClearActionBuffer();
            
            _attackComponent.SetNextLinkageAttackType(AttackComboType.DASH_ATTACK);
            _preInputModule.AddToBuffer("LINKAGE_ATTACK", 1);

            _isAttackPressed = true;
        }

        private void HandleJumpPressed()
        {
            if(_isAttackEndTrigger && !_isJumpPressed)
            {
                ChangeJumpState();
                return;
            }
            
            _isJumpPressed = true;
        }

        public override void Update()
        {
            base.Update();
            if (_isAttackEndTrigger)
                CheckAttackEnd();
        }

        private void CheckAttackEnd()
        {
            _isAttackEndTrigger = false;
            if (_isJumpPressed)
            {
                ChangeJumpState();
            }

            if (_isAttackPressed)
            {
                _attackComponent.SetNextLinkageAttackType(AttackComboType.DASH_ATTACK);
                _player.ChangeState("LINKAGE_ATTACK");
            }
        }
        
        private void HandleDashComplete(Skill dashSKill)
        {
            if (NextState()) return;
            
            _player.ChangeState("IDLE");
        }
        
        private void ChangeJumpState()
        {
            if(_movement.IsGrounded)
                _player.ChangeState("JUMP");
        }

        public override void Exit() 
        {
            _targetDashSkill.CancelSkill();
            
            _targetDashSkill.OnSkillEndEvent.RemoveListener(HandleDashComplete);
            
            _player.PlayerInput.OnJumpPressed -= HandleJumpPressed;
            _player.PlayerInput.OnAttackPressed -= HandleAttackPressed;

            base.Exit();
        }
    }
}