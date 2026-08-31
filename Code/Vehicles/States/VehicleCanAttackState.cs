using Code.Entities;
using Code.Utility.Properties;

namespace Code.Vehicles.States
{
    public abstract class VehicleCanAttackState : VehicleState
    {
        public VehicleCanAttackState(Entity entity, PropertyDataSO animParam) : base(entity, animParam)
        {
        }

        public override void Enter()
        {
            base.Enter();
            _owner.PlayerInput.OnAttackPressed += HandleAttackPressed;
        }

        private void HandleAttackPressed()
        {
            _owner.ChangeState("ATTACK");
        }

        public override void Exit()
        {
            _owner.PlayerInput.OnAttackPressed -= HandleAttackPressed;
            base.Exit();
        }
    }
}