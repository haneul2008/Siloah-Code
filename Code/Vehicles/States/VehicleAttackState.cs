using Code.Combat.Attacks;
using Code.Entities;
using Code.Entities.Modules;
using Code.Players.AttackSystem;
using Code.Players.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Vehicles.States
{
    public class VehicleAttackState : VehicleState
    {
        private MovementAttackDataSO _currentAttackData;
        private PlayerAttackComponent _attackCompo;
        private bool _isJumpPressed;

        public VehicleAttackState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
            _attackCompo = entity.GetModule<PlayerAttackComponent>();
            
            Debug.Assert(_attackCompo != null, "attack component is not found");
        }

        public override void Enter()
        {
            AttackComboType comboType = AttackComboType.GROUND_HIT;
            
            /*if (_movement.IsGrounded)
                comboType = _attackCompo.IsLastAttackSuccess ? AttackComboType.GROUND_HIT : AttackComboType.GROUND_MISS;
            else
                comboType = _attackCompo.IsLastAttackSuccess ? AttackComboType.FLY_HIT : AttackComboType.FLY_MISS;

            if (_movement.IsGrounded) _attackCompo.SetCanAttack(true);

            if (!_attackCompo.CanAttack)
            {
                _owner.ChangeState("IDLE");
                return;
            }*/

            _currentAttackData = _attackCompo.Attack(comboType) as MovementAttackDataSO;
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
            
            if (_isTriggerCall)
                AnimationEnd();
        }

        private void AnimationEnd()
        {
            _isTriggerCall = false;
            
            _attackCompo.ClearComboNumber();
            _owner.ChangeState("IDLE");
        }

        public override void Exit()
        {
            _movement.StopMovement();
            _movement.SetUseGravity(true);
            _movement.SetCanManualMove(true);

            _attackCompo.UnSubscribeAttackTrigger();

            _attackCompo.OnAttackSuccessEvent.RemoveListener(HandleAttackSuccess);

            base.Exit();
        }
    }
}