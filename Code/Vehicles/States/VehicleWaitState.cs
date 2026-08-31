using Code.Entities;
using Code.Entities.FSM;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Vehicles.States
{
    public class VehicleWaitState : EntityState
    {
        private readonly int _InteractLayer;
        private readonly int _VehicleLayer;

        private Entity _owner;
        
        public VehicleWaitState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _InteractLayer = LayerMask.NameToLayer("Interactable");
            _VehicleLayer = LayerMask.NameToLayer("Vehicle");

            _owner = entity;
        }

        public override void Enter()
        {
            base.Enter();
            _owner.gameObject.layer = _InteractLayer;
        }

        public override void Exit()
        {
            _owner.gameObject.layer = _VehicleLayer;
            
            base.Exit();
        }
    }
}