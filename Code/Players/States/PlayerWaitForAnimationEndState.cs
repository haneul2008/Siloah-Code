using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public abstract class PlayerWaitForAnimationEndState : PlayerCanInvincibilityState
    {
        protected PlayerWaitForAnimationEndState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _movement.StopMovement();
            _movement.SetCanManualMove(false);
        }

        public override void Update()
        {
            base.Update();
            if (_isTriggerCall)
            {
                AnimationEnd();
                return;
            }
        }
        
        public override void Exit()
        {
            _movement.SetCanManualMove(true);
            base.Exit();
        }

        protected abstract void AnimationEnd();
    }
}