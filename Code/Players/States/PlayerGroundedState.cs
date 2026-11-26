using Code.Entities;
using Code.Interactable;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerGroundedState : PlayerCanAttackState
    {
        private Interactor _interactor;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _interactor = entity.GetModule<Interactor>();
            Debug.Assert(_interactor != null, "state variable: interactor is null");
        }

        public override void Enter()
        {
            base.Enter();
            _player.PlayerInput.OnJumpPressed += HandleJumpPressed;
            _player.PlayerInput.OnDashPressed += HandleDashPressed;
            _player.PlayerInput.OnInteractPressed += HandleInteractPressed;
        }

        public override void Update()
        {
            base.Update();

            if (!_movement.IsGrounded)
            {
                _player.ChangeState("FALL");
            }
        }

        private void HandleDashPressed()
        {
            var skill = _skillManagement.GetEquipSkill<Skill>(SkillKeyType.DASH);
            if (skill == null || skill.IsCoolDown)
            {
                return;
            }

            if (_movement.IsForceCheckGround())
                _player.ChangeState("DASH");
        }

        private void HandleJumpPressed()
        {
            if (_movement.IsForceCheckGround())
            {
                _player.ChangeState("JUMP");
            }
        }

        private void HandleInteractPressed()
        {
            if (_movement.IsForceCheckGround() && _interactor.GetCurrentInteractableItem() != null)
            {
                _player.ChangeState("INTERACT");
            }
        }

        protected override void HandleAttackPressed()
        {
            if (!_attackCompo.BeginNormalAttack()) return;
            _player.ChangeState("ATTACK");
        }

        protected override void HandleActiveSkillPressed(bool isPressed)
        {
            base.HandleActiveSkillPressed(isPressed);
            if (NextState()) return;
        }

        protected override void HandleUltimateSkillPressed(bool isPressed)
        {
            base.HandleUltimateSkillPressed(isPressed);
            if (NextState()) return;
        }

        public override void Exit()
        {
            _player.PlayerInput.OnInteractPressed -= HandleInteractPressed;
            _player.PlayerInput.OnJumpPressed -= HandleJumpPressed;
            _player.PlayerInput.OnDashPressed -= HandleDashPressed;
            base.Exit();
        }
    }
}
