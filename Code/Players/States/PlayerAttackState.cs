using Code.Combat.Attacks;
using Code.Entities;
using Code.Entities.FSM;
using Code.Players.AttackSystem;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public class PlayerAttackState : PlayerMovementAttackState
    {
        private bool _isJumpPressed;

        public PlayerAttackState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        public override void Enter()
        {
            AttackComboType comboType;
            if (_movement.IsGrounded)
                comboType = _attackCompo.IsLastAttackSuccess ? AttackComboType.GROUND_HIT : AttackComboType.GROUND_MISS;
            else
                comboType = _attackCompo.IsLastAttackSuccess ? AttackComboType.FLY_HIT : AttackComboType.FLY_MISS;

            if (_movement.IsGrounded) _attackCompo.SetCanAttack(true);

            if (!_attackCompo.CanAttack)
            {
                _player.ChangeState("IDLE");
                return;
            }

            _currentAttackData = _attackCompo.Attack(comboType) as MovementAttackDataSO;
            _attackCompo.OnAttackSuccessEvent.AddListener(HandleAttackSuccess);

            base.Enter();

            _isJumpPressed = false;

            _player.PlayerInput.OnDashPressed += HandleDashPressed;
            _player.PlayerInput.OnJumpPressed += HandleJumpPressed;
            _attackCompo.SubscribeAttackTrigger();

            _movement.SetCanManualMove(false);
            _movement.StopMovement();

            SetFacingRight();

            if (!_currentAttackData || _attackCompo.IsImmovableTargetCheck()) return;
            ApplyAttackMovement(_currentAttackData.startAttackForce);
        }

        private void SetFacingRight()
        {
            Vector2 moveDir = _player.PlayerInput.MovementKey;
            if (Mathf.Abs(moveDir.x) > 0)
                _renderer.SetFacingRight(moveDir.x > 0);
        }

        private void HandleDashPressed()
        {
            if (_movement.IsGrounded)
            {
                _preInputModule.AddToBuffer("DASH", 0, false);
            }
        }

        private void HandleJumpPressed() => _isJumpPressed = true;

        private void HandleAttackSuccess()
        {
            _movement.StopMovement();
            
            if (!_currentAttackData || _attackCompo.IsImmovableTargetCheck()) return;
            ApplyAttackMovement(_currentAttackData.successAttackForce);
        }

        public override void Update()
        {
            base.Update();

            if (_isAttackEndTrigger)
            {
                AttackEnd();
            }
            
            if (_isTriggerCall)
                AnimationEnd();
        }

        private bool AttackEnd()
        {
            _isAttackEndTrigger = false;

            CheckJumpPressed();
            
            return CheckCanNextAttack();
        }

        private void AnimationEnd()
        {
            _isTriggerCall = false;
            CheckJumpPressed();

            if (CheckCanNextAttack()) return;

            _attackCompo.ClearComboNumber();
            _player.ChangeState("IDLE");
        }

        private void CheckJumpPressed()
        {
            if (_movement.IsGrounded && _isJumpPressed)
            {
                _preInputModule.ClearActionBuffer();
                _preInputModule.AddToBuffer("JUMP", 0, false);
            }
        }

        private bool CheckCanNextAttack()
        {
            if (!_attackCompo.IsLastAttackSuccess && !_movement.IsGrounded)
            {
                _preInputModule.ClearActionBuffer();
                return false;
            }

            //다음 상태가 공격인데 콤보가 이어질 수 없다면 선입력 버퍼 초기화 
            if (!_attackCompo.CurrentActionData.canContinueAttack
                && _preInputModule.IsSameAsNextBuffer("ATTACK"))
            {
                _preInputModule.ClearActionBuffer();
                return false;
            }

            var stateChangeable = _skillManagement.CurrentUseActiveSkill?.SkillData as IStateChangeable;

            bool isNextAttack = _preInputModule.IsSameAsNextBuffer("ATTACK");
            bool isNextSkill = stateChangeable != null &&
                               _preInputModule.IsSameAsNextBuffer(stateChangeable.StateData.stateName);

            if (_preInputModule.HasActionBuffer() && !isNextAttack && !isNextSkill)
            {
                _attackCompo.ClearComboNumber();
            }

            //다음 상태가 있다면 변경.
            if (NextState())
                return true;

            _preInputModule.ClearActionBuffer();
            return false;
        }

        public override void Exit()
        {
            StopMovementOnHit(_attackCompo.CurrentComboType);
            _movement.SetCanManualMove(true);

            _attackCompo.RefreshComboTimer();
            _attackCompo.UnSubscribeAttackTrigger();

            _player.PlayerInput.OnDashPressed -= HandleDashPressed;
            _player.PlayerInput.OnJumpPressed -= HandleJumpPressed;

            _attackCompo.OnAttackSuccessEvent.RemoveListener(HandleAttackSuccess);

            base.Exit();
        }
    }
}