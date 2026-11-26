using System;
using Code.Entities;
using Code.Utility.Properties;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerDeathState : PlayerCanInvincibilityState
    {
        private bool _isCompleteDeath;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
        }

        public override void Enter()
        {
            base.Enter();
            _movement.SetCanManualMove(false);
            SetLayer(_GhostLayer);
        }
        
        public override void Update()
        {
            base.Update();

            if (IsAnimationComplete() && _isCompleteDeath == false)
            {
                _isCompleteDeath = true;
                _player.OnDeathEndEvent?.Invoke();
            }
        }

        public override void Exit()
        {
            SetLayer(_PlayerLayer);
            _movement.SetCanManualMove(true);
            base.Exit();
        }
    }
}