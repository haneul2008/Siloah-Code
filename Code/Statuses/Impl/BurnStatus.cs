using Code.Combat;
using Code.Entities.Modules;
using Code.Modules;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Statuses.Impl
{
    public class BurnStatus : Status
    {
        public UnityEvent OnApplyDamageEvent;
        
        private BurnStatusDataSO _castedData;
        private HealthModule _health;
        private EntityRenderer _renderer;
        
        private float _lastTime;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _health = owner.GetModule<HealthModule>();
            _renderer = owner.GetModule<EntityRenderer>();
            Debug.Assert(_health != null, $"health module is not found: {owner.name}");
            Debug.Assert(_renderer != null, $"renderer module is not found: {owner.name}");
            
            _castedData = StatusData as BurnStatusDataSO;
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);

            _timer = _castedData.duration;
        }

        public override void UpdateStatus()
        {
            base.UpdateStatus();
            if (_timer <= 0f) return;

            if (_lastTime + _castedData.nextHitTime <= Time.time)
            {
                _lastTime = Time.time;
                
                _health?.AddHealth(-_castedData.damage);
                
                if (_timer <= 0f || !isActiveAndEnabled) return;
                _renderer.PlayColorFlash(this, _castedData.burnVisualColor, _castedData.colorChangeDuration);
                OnApplyDamageEvent?.Invoke();
            }
        }

        public override void End()
        {
            base.End();
            if (_renderer != null)
                _renderer.StopColorFlash(this);
        }

        private void OnDisable() => End();
        private void OnDestroy() => End();
    }
}
