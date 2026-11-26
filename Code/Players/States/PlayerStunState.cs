using System;
using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerStunState : PlayerState
    {
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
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