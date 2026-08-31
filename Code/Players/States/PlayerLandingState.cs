using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public class PlayerLandingState : PlayerWaitForAnimationEndState
    {
        public PlayerLandingState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _movement.OnLandedEvent.Invoke();
        }

        protected override void AnimationEnd()
        {
            _player.ChangeState("IDLE");
        }
    }
}