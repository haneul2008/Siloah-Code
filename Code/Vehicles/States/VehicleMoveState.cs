using Code.Entities;
using Code.Entities.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Vehicles.States
{
    public class VehicleMoveState : VehicleCanAttackState
    {
        public VehicleMoveState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }
        
        public override void Update()
        {
            base.Update();

            Vector2 moveDir = _owner.PlayerInput.MovementKey;
            if(moveDir == Vector2.zero)
            {
                _owner.ChangeState("IDLE");
                return;
            }
            
            Move();
        }

        private void Move()
        {
            Vector2 moveDir = _owner.PlayerInput.MovementKey;
            
            _movement.SetMoveDirection(moveDir);
            
            if(Mathf.Abs(moveDir.x) > 0)
                _renderer.SetFacingRight(moveDir.x > 0);
        }
    }
}