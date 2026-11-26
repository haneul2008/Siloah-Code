using Code.Combat;
using Code.Contexts.Combats;
using Code.Modules;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable.Destructibles
{
    public class Destructible : ModuleOwner, IDamageable
    {
        public bool IsDead { get; set; }
        
        public UnityEvent<int> OnHitEvent;
        public UnityEvent<Destructible> OnDeadEvent;
        
        protected HealthModule _healthModule;

        public override void Initialize()
        {
            base.Initialize();
            
            _healthModule = GetModule<HealthModule>();
            
            Debug.Assert(_healthModule != null, $"Health is null : {gameObject.name}");
        }
        
        protected override void AfterInitialize()
        {
            base.AfterInitialize();
            _healthModule.OnDeadEvent.AddListener(HandleDeathEvent);
            _healthModule.OnHitEvent.AddListener(HandleHitEvent);
        }

        protected virtual void HandleHitEvent(IDamageContext damageContext, int finalDamage)
        {
            OnHitEvent?.Invoke(finalDamage);
        }

        protected virtual void HandleDeathEvent(IDamageContext _)
        {
            if (IsDead) return;
            IsDead = true;
            
            OnDeadEvent?.Invoke(this);
            gameObject.SetActive(false);
        }

        protected virtual void OnDestroy()
        {
            _healthModule.OnDeadEvent.RemoveListener(HandleDeathEvent);
            _healthModule.OnHitEvent.RemoveListener(HandleHitEvent);
        }

        public virtual bool TakeDamage(IDamageContext context) => _healthModule?.TakeDamage(context) ?? false;
    }
}
