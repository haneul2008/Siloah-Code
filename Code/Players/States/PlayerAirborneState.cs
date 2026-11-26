using System;
using Code.Combat;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerAirborneState : PlayerState
    {
        private HealthModule _health;
        private bool _isBoundEnd;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _health = entity.GetModule<HealthModule>();
            
            Debug.Assert(_health != null, $"Health module is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            _isBoundEnd = false;

            _health.CanDamageable = false;
            _movement.SetCanManualMove(false);
            _movement.OnStopBoundEvent.AddListener(HandleStopBound);
        }

        public override void Update()
        {
            base.Update();

            if (!_isBoundEnd) return;
            
            _isBoundEnd = false;
            if (_player.IsDead)
            { 
                _isForceUpdate = false;
                _player.ChangeState("DEATH");
                return;
            }
            
            _player.ChangeState("WAKEUP");
        }

        private void HandleStopBound() => _isBoundEnd = true;

        public override void Exit()
        {
            _health.CanDamageable = true;
            _movement.SetCanManualMove(true);
            _movement.OnStopBoundEvent.RemoveListener(HandleStopBound);
            
            base.Exit();
        }
    }
}