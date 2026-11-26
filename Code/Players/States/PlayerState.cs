using Code.Entities;
using Code.Entities.FSM;
using Code.Entities.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerState : EntityState
    {
        protected Player _player;
        protected EntityMovement _movement;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _player = entity as Player;
            if (_player == null)
            {
                Debug.LogError("state variable: player is null");
                return;
            }
            
            _movement = _player.GetModule<EntityMovement>();
            Debug.Assert(_movement != null, "state variable: movement is null");
        }
    }
}