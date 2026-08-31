using Code.Combat.Attacks;
using Code.Entities;
using Code.Players.AttackSystem;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerMovementAttackState : PlayerCanAttackState
    {
        protected MovementAttackDataSO _currentAttackData;
        
        protected PlayerMovementAttackState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }
        
        protected void ApplyAttackMovement(Vector3 force)
        {
            float moveDirection = _renderer.IsFacingRight ? 1f : -1f;

            var movementVelocity = force;
            movementVelocity.x *= moveDirection;

            _movement.AddForce(movementVelocity);
        }
        
        protected void StopMovementOnHit(AttackComboType comboType)
        {
            if(comboType is AttackComboType.GROUND_HIT or AttackComboType.FLY_HIT or AttackComboType.DASH_ATTACK)
            {
                _movement.StopMovement();
            }

            if (comboType is AttackComboType.FLY_MISS or AttackComboType.FLY_HIT or AttackComboType.RUN_ATTACK && _movement.IsGrounded)
            {
                _movement.OnLandedEvent?.Invoke();
            }
        }
    }
}