using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public abstract class PlayerWaitForAnimationEndState : PlayerCanInvincibilityState
    {
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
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
            if (IsAnimationComplete())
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