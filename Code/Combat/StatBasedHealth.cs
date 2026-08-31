using Code.Entities.StatSystem;
using Code.Modules;
using UnityEngine;

namespace Code.Combat
{
    public class StatBasedHealth : HealthModule, IAfterInitModule
    {
        [SerializeField] protected StatSO healthStat;

        protected EntityStatCompo _statCompo;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            _statCompo = _owner.GetModule<EntityStatCompo>();

            Debug.Assert(healthStat != null, "Player health component: stat component is null");
        }

        public void AfterInitialize()
        {
            MaxHealth = (int)_statCompo.SubscribeStat(healthStat, HandleMaxMaxHealthChange, MaxHealth);
            SetUpHealth(MaxHealth);
        }

        private void OnDestroy()
        {
            _statCompo.UnSubscribeStat(healthStat, HandleMaxMaxHealthChange);
        }

        protected void HandleMaxMaxHealthChange(StatSO stat, float currentValue, float previousValue)
        {
            int changed = (int)(currentValue - previousValue);

            MaxHealth = (int)currentValue;

            CurrentHealth = Mathf.Clamp(
                changed > 0 
                    ? CurrentHealth + changed 
                    : CurrentHealth, 1, MaxHealth);
        }
    }
}