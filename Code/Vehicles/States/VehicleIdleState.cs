using System;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Vehicles.States
{
    [Serializable]
    public class VehicleIdleState : VehicleCanAttackState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }
        
        public override void Enter()
        {
            base.Enter();
            _movement.StopMovement();
            
            CheckMoveState();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            CheckMoveState();
        }
        
        private void CheckMoveState()
        {
            if (_owner.PlayerInput.MovementKey != Vector2.zero)
                _owner.ChangeState("MOVE");
        }
    }
}