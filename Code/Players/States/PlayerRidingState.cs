using Code.Combat;
using Code.Entities;
using Code.Entities.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerRidingState : PlayerCanInvincibilityState
    { 
        private HealthModule _healthModule;
        
        public PlayerRidingState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _healthModule = entity.GetModule<HealthModule>();
            
            Debug.Assert(_healthModule != null, "health module is not found");
        }

        public override void Enter()
        {
            base.Enter();
            _player.PlayerInput.OnInteractPressed += HandleInteractPressed;

            _healthModule.CanDamageable = false;
            _movement.SetIsForceStopState(true);
            _player.transform.localRotation = Quaternion.identity;
            
            SetLayer(_GhostLayer);
        }

        private void HandleInteractPressed()
        {
            _player.transform.SetParent(null);
            _player.ChangeState("IDLE");
        }

        public override void Exit()
        {
            SetLayer(_PlayerLayer);
            _healthModule.CanDamageable = true;
            _movement.SetIsForceStopState(false);
            
            _player.PlayerInput.OnInteractPressed -= HandleInteractPressed;
            base.Exit();
        }
    }
}