using System;
using Code.Combat.Attacks;
using Code.Players.AttackSystem;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerLinkageAttackState : PlayerMovementAttackState
    {
        public override void Enter()
        {
            _currentAttackData = _attackCompo.LinkageAttack() as MovementAttackDataSO;

            base.Enter();
            _attackCompo.SubscribeAttackTrigger();

            _attackCompo.SetNextLinkageAttack(null);

            if (_attackCompo.IsCurrentDashAttack)
                _movement.SetCanManualMove(false);

            if (!_currentAttackData)
            {
                _attackCompo.CancelAttackInput();
                _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
                return;
            }

            ApplyAttackMovement(_currentAttackData.startAttackForce);
        }

        public override void Exit()
        {
            StopMovementOnHit(_attackCompo.CurrentComboData);

            _movement.SetCanManualMove(true);

            _attackCompo.RefreshComboTimer();
            _attackCompo.UnSubscribeAttackTrigger();
            base.Exit();
        }

        public override void Update()
        {
            base.Update();

            if (!_movement.IsGrounded && _movement.VerticalVelocity < 0 &&
                _attackCompo.IsCurrentRunAndAttack)
            {
                _player.ChangeState("FALL");
                return;
            }

            bool animationComplete = IsAnimationComplete();
            if (_isAttackEndTrigger || animationComplete)
            {
                _isAttackEndTrigger = false;
                if (TryContinueAttack(_attackCompo.CurrentActionData?.canContinueAttack ?? false,
                        false)) return;
            }
            
            if (animationComplete &&
                (_attackCompo.IsCurrentRunAndAttack || _attackCompo.IsCurrentDashAttack))
            {
                _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
                return;
            }
        }
    }
}