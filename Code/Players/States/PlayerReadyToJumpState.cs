using System;
using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerReadyToJumpState : PlayerWaitForAnimationEndState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        protected override void AnimationEnd()
        {
            _player.ChangeState("JUMP");
        }
    }
}