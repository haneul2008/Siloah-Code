using System;
using Code.Combat.Attacks;
using Code.Entities;
using Code.Players.AttackSystem;
using Code.Players.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    [Serializable]
    public class PlayerChargeAttackState : PlayerCanMoveState
    {
        private PlayerAttackComponent _attack;
        private MovementAttackDataSO _data;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _attack = entity.GetModule<PlayerAttackComponent>();
        }

        public override void Enter()
        {
            base.Enter();
            _movement.SetCanManualMove(false);
            _movement.SetSpeedMultiplier();
            _movement.StopMovement();

            if (!_attack.CanStartChargeAttack())
            {
                _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
                return;
            }

            _attack.SetCanAttack(true);
            _attack.ClearComboNumber();
            _data = _attack.Attack(_attack.ChargeAttackCombo) as MovementAttackDataSO;
            if (_data == null)
            {
                _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
                return;
            }

            _attack.SubscribeAttackTrigger();
            _attack.OnAttackSuccessEvent.AddListener(HandleHit);
            ApplyForce(_data.startAttackForce);
            _attack.OnChargeAttackStarted?.Invoke();
        }

        private void ApplyForce(Vector3 force)
        {
            if (_attack.IsImmovableTargetCheck()) return;
            force.x *= _renderer.IsFacingRight ? 1f : -1f;
            _movement.AddForceUntilWall(force);
        }

        private void HandleHit()
        {
            _movement.StopMovement();
            if (_data != null) ApplyForce(_data.successAttackForce);
        }

        public override void Update()
        {
            if (IsAnimationComplete())
                _player.ChangeState(_movement.IsGrounded ? "IDLE" : "FALL");
        }

        public override void Exit()
        {
            _attack.UnSubscribeAttackTrigger();
            _attack.OnAttackSuccessEvent.RemoveListener(HandleHit);
            _attack.ClearComboNumber();
            _attack.ClearBufferedAttacks();
            _movement.ClearWallStoppedForce();
            _movement.StopMovement();
            _movement.SetCanManualMove(true);
            _data = null;
            base.Exit();
        }
    }
}
