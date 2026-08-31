using Code.Combat;
using Code.Contexts.Combats;
using Code.Entities.Modules;
using Code.Modules;
using DG.Tweening;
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
        private Color _defaultColor;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _health = owner.GetModule<HealthModule>();
            _renderer = owner.GetModule<EntityRenderer>();
            Debug.Assert(_health != null, $"health module is not found: {owner.name}");
            Debug.Assert(_renderer != null, $"renderer module is not found: {owner.name}");
            
            _castedData = StatusData as BurnStatusDataSO;
            _defaultColor = _renderer.visual.color;
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);

            _timer = _castedData.duration;
        }

        public override void UpdateStatus()
        {
            base.UpdateStatus();

            if (_lastTime + _castedData.nextHitTime <= Time.time)
            {
                _lastTime = Time.time;
                
                _health?.AddHealth(-_castedData.damage);
                
                _renderer.visual.DOColor(_castedData.burnVisualColor, _castedData.colorChangeDuration)
                    .SetLoops(2, LoopType.Yoyo)
                    .OnComplete(() => _renderer.Color = _defaultColor);
                OnApplyDamageEvent?.Invoke();
            }
        }
    }
}