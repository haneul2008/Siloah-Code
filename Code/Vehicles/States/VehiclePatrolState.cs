using System;
using Code.Entities;
using Code.Utility.Properties;
using Code.Vehicles.Modules;
using UnityEngine;

namespace Code.Vehicles.States
{
    [Serializable]
    public class VehiclePatrolState : VehicleState
    {
        private PatrolPointSelector _patrolPointSelector;
        private Vector3 _patrolPoint;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            
            _patrolPointSelector = entity.GetModule<PatrolPointSelector>();
            
            Debug.Assert(_patrolPointSelector != null, $"{nameof(PatrolPointSelector)} is not found");
        }

        public override void Enter()
        {
            base.Enter();
            _patrolPoint = _patrolPointSelector.GetNextPatrolPoint();
            _movement.SetSpeedMultiplier(0.7f);
        }

        public override void Update()
        {
            base.Update();

            Vector3 vec = _patrolPoint - _owner.transform.position;
            Vector3 moveDir = vec.normalized;
            _movement.SetMoveDirection(moveDir);
            _renderer.SetFacingRight(moveDir.x > 0);

            vec.y = 0;
            if (vec.magnitude <= 0.1f)
            {
                _owner.ChangeState("WAIT");
            }
        }

        public override void Exit()
        {
            _movement.SetSpeedMultiplier();
            _movement.StopMovement();
            base.Exit();
        }
    }
}