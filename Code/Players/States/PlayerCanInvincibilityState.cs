using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerCanInvincibilityState : PlayerState
    {
        protected readonly int _GhostLayer;
        protected readonly int _PlayerLayer;
        
        public PlayerCanInvincibilityState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _GhostLayer = LayerMask.NameToLayer("Ghost");
            _PlayerLayer = LayerMask.NameToLayer("Player");
        }
        
        protected void SetLayer(int layer) => _player.gameObject.layer = layer;
    }
}