using System;
using Code.Effects;
using Code.Entities;
using Code.Feedbacks;
using Code.Players.AttackSystem;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerRunState : PlayerGroundedState
    {
        private FoodStepSoundControlModule _footStepSoundControl;
        private ParticleControlModule _particleControl;
        private Vector2 _prevMoveDirection;
        private bool _isAttackTrigger;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _particleControl = entity.GetModule<ParticleControlModule>();
            _footStepSoundControl = entity.GetModule<FoodStepSoundControlModule>();
            
            Debug.Assert(_particleControl != null, $"particle controller is not found: {entity.name}");
            Debug.Assert(_footStepSoundControl != null, $"foot step sound controller is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            _isAttackTrigger = false;
            
            _movement.SetSpeedMultiplier(1.9f);
            _particleControl.PlayEffect("RunEffect");
            _footStepSoundControl.PlayFootstepSound(true);
            
            _prevMoveDirection = _player.PlayerInput.MovementKey;
        }

        public override void Exit()
        {
            _particleControl.StopEffect("RunEffect");
            _footStepSoundControl.StopFootstepSound();
            
            base.Exit();
        }
        
        public override void Update()
        {
            _footStepSoundControl.PlayFootstepSound(true);
            
            if (_isAttackTrigger)
            {
                _attackCompo.SetNextLinkageAttack(_attackCompo.RunAttackCombo);
                _player.ChangeState("LINKAGE_ATTACK");
                return;
            }

            base.Update();
            
            Vector2 moveDir = _player.PlayerInput.MovementKey;

            if (_prevMoveDirection.magnitude > 0.1f)
            {
                bool isOppositeX = moveDir.x != 0 && _prevMoveDirection.x != 0 && !Mathf.Approximately(Mathf.Sign(moveDir.x), Mathf.Sign(_prevMoveDirection.x));
                bool isPureVertical =  moveDir.x == 0 && moveDir.y != 0 && _prevMoveDirection.y != 0;
                bool isAllKeysReleased = moveDir.magnitude < 0.1f;

                if (isOppositeX || isPureVertical || isAllKeysReleased)
                {
                    _player.ChangeState("BRAKING");
                    return;
                }
            }
            
            Move();
            _prevMoveDirection = moveDir;
        }
        
        protected override void HandleAttackPressed()
        {
            _isAttackTrigger = true;
        }
    }
}
