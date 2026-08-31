using Code.Combat;
using Code.Entities;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerIdleState : PlayerGroundedState
    {
        private readonly int _IsBattleStateHash;
        
        public PlayerIdleState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _IsBattleStateHash = Animator.StringToHash("IS_BATTLE_STATE");
        }

        public override void Enter()
        {
            _entityAnimator.SetParam(_IsBattleStateHash, BattleManager.Instance.IsBattle);
            
            base.Enter();
            _movement.StopMovement();
            
            CheckMoveState();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            CheckMoveState();
        }
        
        private void CheckMoveState()
        {
            Vector2 dir = _player.PlayerInput.MovementKey;
            if (dir == Vector2.zero) return;
            
            if(_player.PlayerInput.IsDashPressed && Mathf.Abs(Vector2.Dot(dir, Vector2.right)) != 0)
                _player.ChangeState("RUN");
            else
                _player.ChangeState("MOVE");
        }
    }
}