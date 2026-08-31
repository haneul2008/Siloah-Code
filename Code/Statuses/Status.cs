using System;
using Code.Modules;
using UnityEngine;

namespace Code.Statuses
{
    public abstract class Status : MonoBehaviour
    {
        [field: SerializeField] public StatusDataSO StatusData { get; private set; }
        
        protected ModuleOwner _owner;
        protected float _timer;
        protected float _value;
        
        public event Action<StatusType> OnStatusEnd;

        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
        }

        public virtual void Apply(StatusPayLoad payLoad)
        {
            _timer = payLoad.duration;
            _value = payLoad.value;
        }

        public virtual void UpdateStatus()
        {
            DecreaseTimer();
        }

        public virtual void End()
        {
            _timer = 0f;
        }
        
        private void DecreaseTimer()
        {
            _timer -= Time.deltaTime;
                
            if (_timer <= 0f)
            {
                OnStatusEnd?.Invoke(StatusData.statusType);
            }
        }

        public virtual void Refresh(StatusPayLoad payLoad)
        {
            Apply(payLoad);
            // 딩가딩가 중첩 기술
        }
        
        protected void InvokeStatusEnd(StatusType statusType) => OnStatusEnd?.Invoke(statusType);
    }
}