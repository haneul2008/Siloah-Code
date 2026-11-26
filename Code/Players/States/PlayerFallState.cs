using System;
using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerFallState : PlayerAirState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        public override void Enter()
        {
            base.Enter();
            _player.PlayerInput.OnDashPressed += HandleDashPressed;
            
            _movement.SetSpeedMultiplier(_movement.MoveSpeedMultiplier * 0.85f);
        }

        public override void Update()
        {
            base.Update();

            if (!_movement.IsGrounded) return;
            
            if (NextState())
            {
                _movement.OnLandedEvent?.Invoke();
                return;
            }
            
            _player.ChangeState("LANDING");
        }

        protected override void HandleAttackPressed()
        {
            base.HandleAttackPressed();
            NextState();
        }

        private void HandleDashPressed()
        {
            _preInputModule.AddToBuffer("DASH", 2, false);
        }
        
        public override void Exit()
        {
            _movement.SetSpeedMultiplier();
            _preInputModule.ClearActionBuffer();
            
            _player.PlayerInput.OnDashPressed -= HandleDashPressed;
            
            base.Exit();
        }
    }
}
