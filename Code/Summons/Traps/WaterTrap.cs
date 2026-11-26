using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Entities.Modules;
using Code.Utility.Properties;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Code.Summons.Traps
{
    public class WaterTrap : Trap
    {
        public UnityEvent OnInstalledEvent;
        [SerializeField] private PropertyDataSO openProperty;
        [SerializeField] private PropertyDataSO closeProperty;

        private EntityAnimator _animator;
        private EntityAnimatorTrigger _animTrigger;
        
        public override void SetUp(SummonContext context)
        {
            base.SetUp(context);

            IsTrapActive = false;
            
            _animator = GetModule<EntityAnimator>();
            _animTrigger  = GetModule<EntityAnimatorTrigger>();
            
            _animator.SetParam(openProperty, true);
            
            _animTrigger.OnAnimationEndTrigger += HandleOpened;
        }

        protected override void Trapped()
        {
        }

        public override void Release()
        {
            _animator.SetParam(openProperty, false);
            _animator.SetParam(closeProperty, true);
            _animTrigger.OnAnimationEndTrigger += HandleClosed;
        }

        private void HandleOpened()
        {
            _animTrigger.OnAnimationEndTrigger -= HandleOpened;
            IsTrapActive = true;
            OnInstalledEvent?.Invoke();
        }

        private void HandleClosed()
        {
            _animTrigger.OnAnimationEndTrigger -= HandleClosed;
            _myPool.Push(this);
        }
    }
}
