using System;
using Code.Combat.Attacks;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerAttackState : PlayerMovementAttackState
    {
        private bool _isJumpPressed;

        public override void Enter()
        {
            bool isGrounded = _movement.IsGrounded;
            float height = 0f;
            
            if (!isGrounded && !_movement.TryGetGroundHeight(out height))
                height = float.PositiveInfinity;
            
            var comboGroup = _attackCompo.ResolveNormalComboGroup(isGrounded, height);

            if (isGrounded) _attackCompo.SetCanAttack(true);

            if (!_attackCompo.CanAttack)
            {
                _player.ChangeState("IDLE");
                return;
            }

            _currentAttackData = _attackCompo.Attack(comboGroup) as MovementAttackDataSO;
            _attackCompo.OnAttackSuccessEvent.AddListener(HandleAttackSuccess);

            base.Enter();

            _isJumpPressed = false;

            _player.PlayerInput.OnDashPressed += HandleDashPressed;
            _player.PlayerInput.OnJumpPressed += HandleJumpPressed;
            _attackCompo.SubscribeAttackTrigger();

            _movement.SetCanManualMove(false);
            _movement.StopMovement();

            SetFacingRight();

            if (_currentAttackData == null)
            {
                _attackCompo.CancelAttackInput();
                ChangeIdleState();
                return;
            }
            _attackCompo.NotifyNormalAttackStarted(_movement.IsGrounded);

            if (!_currentAttackData || _attackCompo.IsImmovableTargetCheck()) return;
            ApplyAttackMovement(_currentAttackData.startAttackForce);
        }

        private void SetFacingRight()
        {
            Vector2 moveDir = _player.PlayerInput.MovementKey;
            if (Mathf.Abs(moveDir.x) > 0)
                _renderer.SetFacingRight(moveDir.x > 0);
        }

        private void HandleDashPressed()
        {
            if (_movement.IsGrounded)
            {
                _preInputModule.AddToBuffer("DASH", 0, false);
            }
        }

        private void HandleJumpPressed() => _isJumpPressed = true;

        private void HandleAttackSuccess()
        {
            _movement.StopMovement();
            
            if (!_currentAttackData || _attackCompo.IsImmovableTargetCheck()) return;
            ApplyAttackMovement(_currentAttackData.successAttackForce);
        }

        public override void Update()
        {
            base.Update();

            if (_isAttackEndTrigger)
            {
                if (AttackEnd()) return;
            }
            
            if (IsAnimationComplete())
                AnimationEnd();
        }

        private bool AttackEnd()
        {
            _isAttackEndTrigger = false;

            CheckJumpPressed();
            
            return CheckCanNextAttack();
        }

        private void AnimationEnd()
        {
            CheckJumpPressed();

            if (CheckCanNextAttack()) return;

            _attackCompo.ClearComboNumber();
            ChangeIdleState();
        }

        private void CheckJumpPressed()
        {
            if (_movement.IsGrounded && _isJumpPressed)
            {
                _preInputModule.ClearActionBuffer();
                _preInputModule.AddToBuffer("JUMP", 0, false);
            }
        }

        private bool CheckCanNextAttack()
        {
            if (!_attackCompo.IsLastAttackSuccess && !_movement.IsGrounded)
            {
                _attackCompo.CancelAttackInput();
                _preInputModule.ClearActionBuffer();
                return false;
            }
            
            return TryContinueAttack(_attackCompo.CurrentActionData?.canContinueAttack ?? false,
                _movement.IsGrounded);
        }

        private void ChangeIdleState()
        {
            _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
        }

        public override void Exit()
        {
            StopMovementOnHit(_attackCompo.CurrentComboData);
            _movement.SetCanManualMove(true);

            _attackCompo.RefreshComboTimer();
            _attackCompo.UnSubscribeAttackTrigger();

            _player.PlayerInput.OnDashPressed -= HandleDashPressed;
            _player.PlayerInput.OnJumpPressed -= HandleJumpPressed;

            _attackCompo.OnAttackSuccessEvent.RemoveListener(HandleAttackSuccess);

            base.Exit();
        }
    }
}
