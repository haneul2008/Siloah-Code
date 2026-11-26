using System;
using Code.Modules;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Entities.Modules
{
    [RequireComponent(typeof(Animator))]
    public class EntityAnimator : MonoBehaviour, IModule
    {
        public event Action<PropertyDataSO, object> OnAnimationPlay;
        public PropertyDataSO CurrentAnimation { get; private set; }
        
        protected Animator _animator;

        public void Initialize(ModuleOwner owner)
        {
            _animator = GetComponent<Animator>();
        }

        public void SetParam(PropertyDataSO property, float value, float dampTime)
        {
            _animator.SetFloat(property.propertyHash, value, dampTime, Time.deltaTime);
            OnAnimationPlay?.Invoke(property, value);
            CurrentAnimation = property;
        }

        public void SetParam(PropertyDataSO property, float value)
        {
            _animator.SetFloat(property.propertyHash, value);
            OnAnimationPlay?.Invoke(property, value);
            CurrentAnimation = property;
        }

        public void SetParam(PropertyDataSO property, int value)
        {
            _animator.SetInteger(property.propertyHash, value);
            OnAnimationPlay?.Invoke(property, value);
            CurrentAnimation = property;
        }

        public void SetParam(PropertyDataSO property, bool value)
        {
            _animator.SetBool(property.propertyHash, value);
            OnAnimationPlay?.Invoke(property, value);
            CurrentAnimation = property;
        }

        public void SetParam(PropertyDataSO property)
        {
            _animator.SetTrigger(property.propertyHash);
            OnAnimationPlay?.Invoke(property, null);
            CurrentAnimation = property;
        }

        public void SetParam(PropertyDataSO param, object value)
        {
            if(value is bool boolValue)
                SetParam(param, boolValue);
            else if (value is float floatValue)
                SetParam(param, floatValue);
            else if (value is int intValue)
                SetParam(param, intValue);
            else
                SetParam(param);
        }

        #region Temp

        public void SetParam(int hash, float value) => _animator.SetFloat(hash, value);
        public void SetParam(int hash, int value) => _animator.SetInteger(hash, value);
        public void SetParam(int hash, bool value) => _animator.SetBool(hash, value);
        public void ChangeParam(int oldHash, int newHash)
        {
            _animator.SetBool(oldHash, false);
            _animator.SetBool(newHash, true);
        }

        public void SetParam(int hash) => _animator.SetTrigger(hash);

        #endregion

        public void ForceUpdate(float deltaTime = 0)
        {
            if (_animator != null && _animator.isActiveAndEnabled)
                _animator.Update(deltaTime);
        }

        public AnimatorStateInfo GetCurrentAnimatorStateInfo()
            => _animator.GetCurrentAnimatorStateInfo(0);

        public void StartPlayAnimator() => _animator.StopPlayback();
        public void StopPlayAnimator() => _animator.StartPlayback();

        public void AnimatorEnable(bool isEnabled)
        {
            _animator.enabled = isEnabled;
        }
    }
}