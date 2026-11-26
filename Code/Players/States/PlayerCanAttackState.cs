using Code.Entities;
using Code.Entities.FSM;
using Code.Players.Modules;
using Code.Players.States.PlayerSkillStates;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerCanAttackState : PlayerCanUseSkillState
    {
        protected PlayerAttackComponent _attackCompo;
        private PlayerSoulManagement _soulManagement;

        private bool _canSlotChanged;

        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _soulManagement = entity.GetModule<PlayerSoulManagement>();
            _attackCompo = entity.GetModule<PlayerAttackComponent>();

            Debug.Assert(_attackCompo != null, "state variable: attack component is null");
            Debug.Assert(_soulManagement != null, "state variable: ability management is null");
        }

        public override void Enter()
        {
            base.Enter();

            _canSlotChanged = true;
            if (_movement.IsGrounded) _attackCompo.SetCanAttack(true);

            _player.PlayerInput.OnAttackPressed += HandleAttackPressed;
            _player.PlayerInput.OnSlotChangePressed += HandleSlotChangePressed;
        }

        protected virtual void HandleAttackPressed()
        {
            _attackCompo.BufferNormalAttack(_movement.IsGrounded);
        }

        protected override bool NextState()
        {
            if (!_preInputModule.TryPeekNextAction(out var next)) return false;

            if (next.StateName == "ATTACK")
                _attackCompo.SetBufferedAttackInput(next.Id);
            else
            {
                var skillState = _skillManagement.CurrentUseActiveSkill?.SkillData as IStateChangeable;
                if (skillState == null || next.StateName != skillState.StateData.stateName)
                    _attackCompo.ClearComboNumber();
            }

            return base.NextState();
        }

        private async void HandleSlotChangePressed()
        {
            if (!_canSlotChanged) return;

            _canSlotChanged = false;

            if (_soulManagement.CanChangeSlot())
                _soulManagement.ChangeSlot();

            await Awaitable.WaitForSecondsAsync(0.5f, _entity.destroyCancellationToken);
            _canSlotChanged = true;
        }

        protected override void UseActiveSkill(SkillKeyType keyType, bool isPressed = true)
        {
            if (!isPressed) return;
            if (keyType == SkillKeyType.PASSIVE_SKILL
                || keyType == SkillKeyType.SWITCH_PASSIVE_SKILL
                || SkillKeyType.SKILL_END == keyType)
                return;

            var skill = _skillManagement.GetEquipSkill<Skill>(keyType);
            SkillUseFailType failType = SkillUseFailType.NONE;

            if (skill == null || !skill.CanUseSkill(out failType))
            {
                if (skill != null)
                {
                    _skillManagement.OnSkillUseFailEvent?.Invoke(failType);
                    Debug.Log($"스킬이 사용가능 조건을 불충족 했습니다. : {failType}");
                }
                else
                    Debug.Log($"장착하고 있는 스킬 없음 {keyType}");

                return;
            }

            _skillManagement.SetCurrentSkill(skill);

            if (skill.SkillData is IStateChangeable stateChangeable)
            {
                string nextSkillStateName;

                if (skill is IChargeable { IsCharging: false } chargeable)
                {
                    chargeable.StartCharging();
                    nextSkillStateName = "CHARGING";
                }
                else
                    nextSkillStateName = stateChangeable.StateData.stateName;

                if (stateChangeable.IsPreInput)
                {
                    _preInputModule.AddToBuffer(nextSkillStateName, 0, false);
                }
                else
                    _player.ChangeState(nextSkillStateName);
            }
            else
                _skillManagement.TryUseSkill(skill);
        }

        public override void Exit()
        {
            _player.PlayerInput.OnAttackPressed -= HandleAttackPressed;
            _player.PlayerInput.OnSlotChangePressed -= HandleSlotChangePressed;

            base.Exit();
        }
    }
}
