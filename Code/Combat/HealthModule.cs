using Code.Contexts.Combats;
using Code.Modules;
using Code.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Combat
{
    public class HealthModule : MonoBehaviour, IModule
    {
        public bool CanDamageable { get; set; } = true;

        public UnityEvent<int> OnHealEvent;
        public UnityEvent<IDamageContext, int> OnHitEvent;
        public UnityEvent<int, int> OnHealthChangeEvent;
        public UnityEvent OnDeadEvent;

        [field: SerializeField] public int MaxHealth { get; protected set; } = 100;

        private int _currentHealth;

        public int CurrentHealth
        {
            get => _currentHealth;
            protected set
            {
                _currentHealth = Mathf.Clamp(value, 0, MaxHealth);
                OnHealthChangeEvent?.Invoke(_currentHealth, MaxHealth);
                
                if(_currentHealth <= 0) 
                    OnDeadEvent?.Invoke();
            }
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

        public void TakeDamage(IDamageContext context)
        {
            if (CanDamageable == false) return;

            int finalDamage = CombatUtility.CalculateDamage(context, _damageable);
            CurrentHealth -= finalDamage;
            OnHitEvent?.Invoke(context, finalDamage);
        }

        public void AddHealth(int amount)
        {
            CurrentHealth += amount;
            OnHealEvent?.Invoke(amount);
        }

        public void SetUpHealth(int maxHealth)
        {
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }
    }
}