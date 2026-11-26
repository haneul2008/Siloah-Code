using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public abstract class PlayerAirState : PlayerCanAttackState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        public override void Enter()
        {
            base.Enter();
            _player.OnHitEvent.AddListener(HandleMoveSpeedReset);
        }

        public override void Exit()
        {
            _player.OnHitEvent.RemoveListener(HandleMoveSpeedReset);
            base.Exit();
        }

        public override void Update()
        {
            base.Update();

            if (_player.PlayerInput.MovementKey.magnitude > 0.1f)
                Move();
        }
        
        private void HandleMoveSpeedReset(int _)
        {
            _movement.SetSpeedMultiplier();
        }
    }
}