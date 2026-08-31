using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public class PlayerReadyToJumpState : PlayerWaitForAnimationEndState
    {
        public PlayerReadyToJumpState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        protected override void AnimationEnd()
        {
            _player.ChangeState("JUMP");
        }
    }
}