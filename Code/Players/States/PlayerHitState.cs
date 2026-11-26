using System;
using Code.Combat;
using Code.Entities;
using Code.Players.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerHitState : PlayerState
    {
        private HealthModule _health;
        private PlayerInvincibleModule _invincibleModule;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _health = entity.GetModule<HealthModule>();
            _invincibleModule = entity.GetModule<PlayerInvincibleModule>();
            
            Debug.Assert(_health != null, $"health module is not found: {entity.name}");
            Debug.Assert(_invincibleModule != null, $"invincible module is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            
            _health.CanDamageable = false;
            _movement.SetCanManualMove(false);
        }

        public override void Exit()
        {
            _health.CanDamageable = true;
            _movement.SetCanManualMove(true);
            base.Exit();
        }

        public override void Update()
        {
            base.Update();

            if (!IsAnimationComplete()) return;
            
            if (_player.IsDead)
            {
                _isForceUpdate = false;
                _player.ChangeState("DEATH");
                return;
            }
            
            _invincibleModule.StartInvincible();
            _player.ChangeState("IDLE");
        }
    }
}