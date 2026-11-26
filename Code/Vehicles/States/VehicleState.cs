using Code.Entities;
using Code.Entities.FSM;
using Code.Entities.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Vehicles.States
{
    public class VehicleState : EntityState
    {
        protected Vehicle _owner;
        protected EntityMovement _movement;
        protected EntityRenderer _renderer;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _owner = entity as Vehicle;
            if (_owner == null)
            {
                Debug.LogError("state variable: vehicle is null");
                return;
            }
            
            _movement = _owner.GetModule<EntityMovement>();
            _renderer = entity.GetModule<EntityRenderer>();
            
            Debug.Assert(_renderer != null, "state variable: renderer is null");
            Debug.Assert(_movement != null, "state variable: movement is null");
        }
    }
}