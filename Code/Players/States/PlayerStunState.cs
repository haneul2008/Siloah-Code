using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public class PlayerStunState : PlayerState
    {
        
        public PlayerStunState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _movement.SetCanManualMove(false);
        }

        public override void Exit()
        {
            _movement.SetCanManualMove(true);
            
            base.Exit();
        }
    }
}