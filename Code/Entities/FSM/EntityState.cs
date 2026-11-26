using System;
using Code.Entities.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Entities.FSM
{
    public abstract class EntityState : ICloneable
    {
        protected Entity _entity;
        protected PropertyDataSO _animParam;
        protected EntityAnimator _entityAnimator;
        protected EntityAnimatorTrigger _animatorTrigger;
        protected bool _isForceUpdate;
        private bool _isTriggerCall;

        public virtual void InitState(Entity entity, PropertyDataSO animParam)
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
        
        protected bool IsAnimationComplete()
        {
            if (_isTriggerCall)
                return true;

            AnimatorStateInfo info = _entityAnimator.GetCurrentAnimatorStateInfo();

            if (info.shortNameHash != _animParam.propertyHash)
                return false;

            return info.normalizedTime >= 1f;
        }

        public virtual void AnimationEndTrigger() => _isTriggerCall = true;

        public virtual object Clone() => MemberwiseClone();
    }
}