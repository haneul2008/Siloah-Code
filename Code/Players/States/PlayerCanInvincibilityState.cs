using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerCanInvincibilityState : PlayerState
    {
        protected int _GhostLayer;
        protected int _PlayerLayer;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _GhostLayer = LayerMask.NameToLayer("Ghost");
            _PlayerLayer = LayerMask.NameToLayer("Player");
        }
        
        protected void SetLayer(int layer) => _player.gameObject.layer = layer;
    }
}