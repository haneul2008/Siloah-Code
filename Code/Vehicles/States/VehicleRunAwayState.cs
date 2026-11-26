using System;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Vehicles.States
{
    [Serializable]
    public class VehicleRunAwayState : VehicleState
    {
        private Vector2 _moveDir;
        private int _GhostLayer;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _GhostLayer = LayerMask.NameToLayer("Ghost");
        }

        public override void Enter()
        {
            base.Enter();

            _movement.StopMovement();

            _entity.gameObject.layer = _GhostLayer;
            
            int dir = UnityEngine.Random.Range(-1, 1);
            dir = (dir == 0) ? 1 : -1;
            _moveDir = Vector2.right * dir;
        }

        public override void Update()
        {
            base.Update();
            _movement.SetMoveDirection(_moveDir);
            
            if(Mathf.Abs(_moveDir.x) > 0)
                _renderer.SetFacingRight(_moveDir.x > 0);
        }
    }
}