using System;
using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerLandingState : PlayerWaitForAnimationEndState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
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