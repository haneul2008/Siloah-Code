using System;
using Code.Effects;
using Code.Entities;
using Code.Feedbacks;
using Code.Haptic;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerBrakingState : PlayerState
    {
        private ParticleControlModule _particleControl;
        private HapticControlModule _hapticControl;
        private LongSoundControlModule _longSoundControl;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _particleControl = entity.GetModule<ParticleControlModule>();
            _hapticControl = entity.GetModule<HapticControlModule>();
            _longSoundControl = entity.GetModule<LongSoundControlModule>();
            
            Debug.Assert(_hapticControl != null, $"haptic controller is not found: {entity.name}");
            Debug.Assert(_particleControl != null, $"particle controller is not found: {entity.name}");
            Debug.Assert(_longSoundControl != null, $"long sound controller is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            
            _movement.SetSpeedMultiplier(0.75f);
            _hapticControl.PlayHaptic("BrakeHaptic");
            _particleControl.PlayEffect("BrakeEffect");
            _longSoundControl.PlaySound("BrakeSound");
        }

        public override void Exit()
        {
            _particleControl.StopEffect("BrakeEffect");
            _longSoundControl.StopSound("BrakeSound");
            
            _movement.StopMovement();
            _movement.SetSpeedMultiplier();
            
            _movement.CanManualMove = true;
            base.Exit();
        }

        public override void Update()
        {
            base.Update();
            if (IsAnimationComplete())
            {
                _player.ChangeState("IDLE");
            }
        }
    }
}