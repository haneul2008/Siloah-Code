using System;
using Code.Combat;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerIdleState : PlayerGroundedState
    {
        [SerializeField] private PropertyDataSO isBattleStateProperty;

        public override void Enter()
        {
            _entityAnimator.SetParam(isBattleStateProperty, BattleManager.Instance.IsBattle);
            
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
            if (dir == Vector2.zero || !_movement.IsGrounded) return;
            
            if(_player.PlayerInput.IsDashPressed && Mathf.Abs(Vector2.Dot(dir, Vector2.right)) != 0)
                _player.ChangeState("RUN");
            else
                _player.ChangeState("MOVE");
        }
    }
}