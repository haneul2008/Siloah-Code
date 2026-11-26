using System;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerJumpState : PlayerAirState
    {
        private const float _WaitForKeyInputTime = 0.1f;
        private float _startTime;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        public override void Enter()
        {
            base.Enter();
            
            _player.PlayerInput.OnJumpReleased += HandleJumpReleased;

            _startTime = Time.time;
            
            _movement.SetSpeedMultiplier(_movement.MoveSpeedMultiplier * 0.9f);
            _movement.Jump();
            
            if(!_player.PlayerInput.IsJumpPressed) HandleJumpReleased();
        }

        public override void Update()
        {
            base.Update();

            if (_movement.VerticalVelocity < 0)
            {
                _player.ChangeState("FALL");
            }
            
            if (Time.time - _startTime < _WaitForKeyInputTime) return;
            
            if(NextState()) _movement.SetSpeedMultiplier();
            _preInputModule.ClearActionBuffer();
        }
        
        private void HandleJumpReleased()
        {
            _movement.SetGravityMultiplier(this, 0.9f);
        }

        public override void Exit()
        {
            _movement.RemoveGravityMuliplier(this);
            _player.PlayerInput.OnJumpReleased -= HandleJumpReleased;
            base.Exit();
        }
    }
}
