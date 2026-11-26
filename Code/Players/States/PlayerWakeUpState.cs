using System;
using Code.Combat;
using Code.Entities;
using Code.Players.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerWakeUpState : PlayerWaitForAnimationEndState
    {
        HealthModule _health;
        private PlayerInvincibleModule _invincibleModule;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _health = entity.GetModule<HealthModule>();
            _invincibleModule = entity.GetModule<PlayerInvincibleModule>();
            
            Debug.Assert(_health != null, $"Health module is not found: {entity.name}");
            Debug.Assert(_invincibleModule != null, $"Invincible module is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            _health.CanDamageable = false;
            _movement.SetUseGravity(false);
            SetLayer(_GhostLayer);
        }

        public override void Exit()
        {
            SetLayer(_PlayerLayer);
            _health.CanDamageable = true;
            _movement.SetUseGravity(true);
            
            _invincibleModule.StartInvincible();
            
            base.Exit();
        }

        protected override void AnimationEnd()
        {
            _player.ChangeState("IDLE");
        }
    }
}