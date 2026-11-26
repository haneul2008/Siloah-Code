using Code.Contexts.Combats;
using Code.Modules;
using Code.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Combat
{
    public class HealthModule : MonoBehaviour, IModule
    {
        [field: SerializeField] public bool CanDamageable { get; set; } = true;

        public UnityEvent<int> OnHealEvent;
        public UnityEvent<int, int> OnHealthChangeEvent;
        public UnityEvent<IDamageContext, int> OnHitEvent;
        public UnityEvent<IDamageContext> OnDeadEvent;

        [field: SerializeField] public int MaxHealth { get; protected set; } = 100;

        private int _currentHealth;

        public int CurrentHealth
        {
            get => _currentHealth;
            protected set => SetCurrentHealth(value);
        }

        protected ModuleOwner _owner;
        protected IDamageable _damageable;

        public virtual void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            _damageable = owner as IDamageable;
            Debug.Assert(_damageable != null, $"Owner is not damageable : {owner}");
            SetUpHealth(MaxHealth);
        }

        public virtual bool TakeDamage(IDamageContext context)
        {
            if (CanDamageable == false) return false;

            int finalDamage = CombatUtility.CalculateDamage(context, _damageable);
            SetCurrentHealth(CurrentHealth - finalDamage, context);
            OnHitEvent?.Invoke(context, finalDamage);

            return true;
        }

        protected void SetCurrentHealth(int value, IDamageContext context = null)
        {
            _currentHealth = Mathf.Clamp(value, 0, MaxHealth);
            OnHealthChangeEvent?.Invoke(_currentHealth, MaxHealth);
            
            if (CurrentHealth <= 0)
                OnDeadEvent?.Invoke(context);
        }
        
        public void AddHealth(int amount)
        {
            CurrentHealth += amount;
            OnHealEvent?.Invoke(amount);
        }

        public void ForceKill()
        {
            if (CurrentHealth <= 0) return;

            CurrentHealth = 0;
        }

        public void SetUpHealth(int maxHealth)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }
    }
}
