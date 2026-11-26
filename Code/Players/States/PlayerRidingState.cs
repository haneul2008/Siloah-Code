using System;
using Code.Combat;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerRidingState : PlayerCanInvincibilityState
    {
        [SerializeField] private PropertyDataSO rideRunProperty;
        
        private HealthModule _healthModule;
        private bool _isMovement;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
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

        public override void Update()
        {
            base.Update();

            bool isMovement = _player.PlayerInput.MovementKey.magnitude > 0;
            
            if (_isMovement == isMovement) return;
            _isMovement = isMovement;
            _entityAnimator.SetParam(rideRunProperty, _isMovement);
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