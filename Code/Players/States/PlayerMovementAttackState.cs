using Code.Combat.Attacks;
using Code.Players.AttackSystem;
using Code.Players.AttackSystem.Data;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerMovementAttackState : PlayerCanAttackState
    {
        protected MovementAttackDataSO _currentAttackData;

        protected void ApplyAttackMovement(Vector3 force)
        {
            float moveDirection = _renderer.IsFacingRight ? 1f : -1f;

            var movementVelocity = force;
            movementVelocity.x *= moveDirection;

            _movement.AddForceUntilWall(movementVelocity);
        }

        protected bool TryContinueAttack(bool allowNormalAttack, bool allowCharge)
        {
            if (_preInputModule.TryPeekNextAction(out var next) &&
                next.StateName != "ATTACK" && next.Priority <= 1)
                return NextState();

            if (allowCharge && _attackCompo.TryEnterChargePrepare()) return true;
            if (!allowNormalAttack) _attackCompo.ClearBufferedAttacks();
            
            return NextState();
        }
        
        protected void StopMovementOnHit(AttackComboDataSO combo)
        {
            if (combo == null) return;
            if (combo.stopMovementOnExit)
            {
                _movement.StopMovement();
            }

            if (combo.notifyLandingOnGroundedExit && _movement.IsGrounded)
            {
                _movement.OnLandedEvent?.Invoke();
            }
        }

        public override void Exit()
        {
            _movement.ClearWallStoppedForce();
            base.Exit();
        }
    }
}
