using Code.Entities;
using Code.Players.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Players.States
{
    public abstract class PlayerCanPreInputState : PlayerCanMoveState
    {
        protected PlayerPreInputModule _preInputModule;
        protected bool _isAttackEndTrigger;
        
        public override void InitState(Entity entity, PropertyDataSO animParam)
        {
            base.InitState(entity, animParam);
            _preInputModule = entity.GetModule<PlayerPreInputModule>();
            Debug.Assert(_preInputModule != null, $"Pre-Input module is not found: {entity.name}");
        }

        public override void Enter()
        {
            base.Enter();
            _isAttackEndTrigger = false;
            _animatorTrigger.OnAttackEndTrigger += AttackEndTrigger;
        }

        public override void Exit()
        {
            _animatorTrigger.OnAttackEndTrigger -= AttackEndTrigger;
            
            base.Exit();
        }
        
        protected virtual bool NextState()
        {
            if (_preInputModule.CheckNextAction(out string stateName))
            {
                _player.ChangeState(stateName, true);
                return true;
            }
            
            return false;
        }

        private void AttackEndTrigger() => _isAttackEndTrigger = true;
    }
}
