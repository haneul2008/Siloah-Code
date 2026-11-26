using System;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerChargeAttackPrepareState : PlayerCanAttackState
    {
        [SerializeField, Min(0f)] private float minimumPrepareTime = 0.08f;
        private bool _poseReady;
        private float _enteredAt;

        public override void Enter()
        {
            _poseReady = false;
            _enteredAt = Time.time;

            base.Enter();

            _animatorTrigger.OnChargeReadyToRelease += HandlePoseReady;
            _player.PlayerInput.OnJumpPressed += HandleJump;
            _player.PlayerInput.OnDashPressed += HandleDash;

            _movement.SetCanManualMove(false);
            _movement.SetSpeedMultiplier();
            _movement.StopMovement();
        }

        public override void Update()
        {
            if (!_attackCompo.HasCurrentCharge || !_movement.IsGrounded)
            {
                _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
                return;
            }

            if (NextState()) return;

            if (_poseReady && Time.time - _enteredAt >= minimumPrepareTime)
                _attackCompo.TryReleaseCharge();
        }

        protected override void HandleAttackPressed() { }

        private void HandlePoseReady() => _poseReady = true;

        private void HandleJump()
        {
            if (_movement.IsGrounded) _player.ChangeState("JUMP");
        }

        private void HandleDash()
        {
            var skill = _skillManagement.GetEquipSkill<Skill>(SkillKeyType.DASH);
            if (_movement.IsGrounded && skill != null && !skill.IsCoolDown)
                _player.ChangeState("DASH");
        }

        public override void Exit()
        {
            _animatorTrigger.OnChargeReadyToRelease -= HandlePoseReady;
            _player.PlayerInput.OnJumpPressed -= HandleJump;
            _player.PlayerInput.OnDashPressed -= HandleDash;
            _movement.SetCanManualMove(true);
            base.Exit();
        }
    }
}
