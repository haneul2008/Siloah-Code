using Code.Combat.Attacks;
using Code.Entities;
using Code.Players.AttackSystem;
using Code.Utility.Properties;

namespace Code.Players.States
{
    public class PlayerLinkageAttackState : PlayerMovementAttackState
    {
        public PlayerLinkageAttackState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        public override void Enter()
        {
            _currentAttackData = _attackCompo.LinkageAttack() as MovementAttackDataSO;
            
            base.Enter();
            _attackCompo.SubscribeAttackTrigger();

            _attackCompo.SetNextLinkageAttackType(AttackComboType.NONE);
            
            if(_attackCompo.CurrentComboType == AttackComboType.DASH_ATTACK)
                _movement.SetCanManualMove(false);
            
            if (!_currentAttackData) return;
            ApplyAttackMovement(_currentAttackData.startAttackForce);
        }

        public override void Exit()
        {
            StopMovementOnHit(_attackCompo.CurrentComboType);
            
            _movement.SetCanManualMove(true);
            
            _attackCompo.RefreshComboTimer();
            _attackCompo.UnSubscribeAttackTrigger();
            base.Exit();
        }

        public override void Update()
        {
            base.Update();
            
            if (_movement.VerticalVelocity < 0 && _attackCompo.CurrentComboType == AttackComboType.RUN_ATTACK)
            {
                _player.ChangeState("FALL");
            }

            if (_isTriggerCall && _attackCompo.CurrentComboType == AttackComboType.DASH_ATTACK)
            {
                _player.ChangeState("IDLE");
            }
        }
    }
}