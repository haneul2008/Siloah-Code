using System;
using Code.Entities;
using Code.Feedbacks;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerMoveState : PlayerGroundedState
    {
        private FoodStepSoundControlModule _footStepSoundControl;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _footStepSoundControl = entity.GetModule<FoodStepSoundControlModule>();
            
            Debug.Assert(_footStepSoundControl != null, $"food step sound controller is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            _movement.SetSpeedMultiplier();
            _footStepSoundControl.PlayFootstepSound();
        }

        public override void Exit()
        {
            _footStepSoundControl.StopFootstepSound();
            
            base.Exit();
        }

        public override void Update()
        {
            base.Update();

            _footStepSoundControl.PlayFootstepSound();
            
            Vector2 moveDir = _player.PlayerInput.MovementKey;

            if (_player.PlayerInput.IsDashPressed && Mathf.Abs(Vector2.Dot(moveDir, Vector2.right)) != 0)
            {
                _player.ChangeState("RUN");
                return;
            }
            
            if(moveDir.magnitude < 0.1f)
            {
                _player.ChangeState("IDLE");
                return;
            }
            
            Move();
        }
    }
}