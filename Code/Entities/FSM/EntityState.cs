using Code.Entities.Modules;
using Code.Utility.Properties;

namespace Code.Entities.FSM
{
    public abstract class EntityState
    {
        protected Entity _entity;
        protected PropertyDataSO _animParam;
        protected EntityAnimator _entityAnimator;
        protected EntityAnimatorTrigger _animatorTrigger;
        protected bool _isTriggerCall;
        protected bool _isForceUpdate;

        protected EntityState(Entity entity, PropertyDataSO animParam)
        {
            _entity = entity;
            _animParam = animParam;
            _entityAnimator = entity.GetModule<EntityAnimator>();
            _animatorTrigger = entity.GetModule<EntityAnimatorTrigger>();
        }

        public virtual void Enter()
        {
            _entityAnimator.SetParam(_animParam, true);
            _isTriggerCall = false;
            _isForceUpdate = true;
            _animatorTrigger.OnAnimationEndTrigger += AnimationEndTrigger;
        }

        public virtual void Update(){ }
        
        public virtual void FixedUpdate(){ }

        public virtual void Exit()
        {
            _animatorTrigger.OnAnimationEndTrigger -= AnimationEndTrigger;
            _entityAnimator.SetParam(_animParam, false);
            if(_isForceUpdate)
                _entityAnimator.ForceUpdate();
        }

        public virtual void AnimationEndTrigger() => _isTriggerCall = true;
    }
}