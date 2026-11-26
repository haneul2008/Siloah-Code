using System;
using Code.Entities;
using Code.Utility.Properties;
using Code.Vehicles.Modules;
using UnityEngine;

namespace Code.Vehicles.States
{
    [Serializable]
    public class VehicleUseState : VehicleState
    {
        private PatrolPointSelector _patrolPointSelector;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            
            _patrolPointSelector = entity.GetModule<PatrolPointSelector>();
            
            Debug.Assert(_patrolPointSelector != null, $"{nameof(PatrolPointSelector)} is not found");
        }

        public override void Enter()
        {
            base.Enter();
            _owner.PlayerInput.OnInteractPressed += HandleInteractPressed;
        }

        private void HandleInteractPressed()
        {
            _owner.ChangeState("WAIT");
            _patrolPointSelector.SetThisPosDefaultPoint();
        }

        public override void Exit()
        {
            _movement.StopMovement();
            _owner.PlayerInput.OnInteractPressed -= HandleInteractPressed;
            base.Exit();
        }
    }
}