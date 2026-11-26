using System;
using Code.Combat.Attacks;
using Code.Entities;
using Code.Players.AttackSystem;
using Code.Utility.Properties;
using Code.Vehicles.Modules;
using UnityEngine;

namespace Code.Vehicles.States
{
    [Serializable]
    public class VehicleAttackState : VehicleState
    {
        private MovementAttackDataSO _currentAttackData;
        private VehicleAttackComponent _attackCompo;
        private bool _isJumpPressed;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _attackCompo = entity.GetModule<VehicleAttackComponent>();
            
            Debug.Assert(_attackCompo != null, "attack component is not found");
        }

        public override void Enter()
        {
            _currentAttackData = _attackCompo.Attack(_attackCompo.DefaultAttackCombo) as MovementAttackDataSO;
            _attackCompo.OnAttackSuccessEvent.AddListener(HandleAttackSuccess);

            base.Enter();
            
            _attackCompo.SubscribeAttackTrigger();

            _movement.SetCanManualMove(false);

            SetFacingRight();

            if (!_currentAttackData) return;
            ApplyAttackMovement(_currentAttackData.startAttackForce);
        }

        private void ApplyAttackMovement(Vector3 force)
        {
            float moveDirection = _renderer.IsFacingRight ? 1f : -1f;

            var movementVelocity = force;
            movementVelocity.x *= moveDirection;
            movementVelocity.z *= moveDirection;

            _movement.AddForce(movementVelocity);
        }

        private void SetFacingRight()
        {
            Vector2 moveDir = _owner.PlayerInput.MovementKey;
            if (Mathf.Abs(moveDir.x) > 0)
                _renderer.SetFacingRight(moveDir.x > 0);
        }

        private void HandleAttackSuccess()
        {
            _movement.StopMovement();
            ApplyAttackMovement(_currentAttackData.successAttackForce);
        }

        public override void Update()
        {
            base.Update();
            
            if (IsAnimationComplete())
                AnimationEnd();
        }

        private void AnimationEnd()
        {
            _attackCompo.ClearComboNumber();
            _owner.ChangeState("IDLE");
        }

        public override void Exit()
        {
            _movement.StopMovement();
            _movement.SetUseGravity(true);
            _movement.SetCanManualMove(true);

            _attackCompo.UnSubscribeAttackTrigger();
            _attackCompo.RefreshComboTimer();

            _attackCompo.OnAttackSuccessEvent.RemoveListener(HandleAttackSuccess);

            base.Exit();
        }
    }
}
