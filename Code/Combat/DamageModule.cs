using System;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Souls.Core;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Combat
{
    public class DamageModule : MonoBehaviour, IModule, IAfterInitModule
    {
        public event Action<DamageContext> OnBeforeDamageCalculate;

        [SerializeField] private StatSO criticalStat;

        //크리티컬시 기본 데미지에서 추가되는 데미지(damage = default damage + (default damage * percent))
        [SerializeField] private StatSO criticalDamageStat; //퍼센트다

        private EntityStatCompo _statCompo;

        private float _criticalPercent;
        private float _criticalDamagePercent;

        public virtual void Initialize(ModuleOwner owner)
        {
            _statCompo = owner.GetModule<EntityStatCompo>();
            Debug.Assert(_statCompo != null, "state variable: stat compo is null");
        }

        public void AfterInitialize()
        {
            _criticalPercent = _statCompo.SubscribeStat(criticalStat, HandleCriticalPercentChanged, 0);
            _criticalDamagePercent =
                _statCompo.SubscribeStat(criticalDamageStat, HandleCriticalDamagePercentChanged, 0);
        }

        private void OnDestroy()
        {
            _statCompo.UnSubscribeStat(criticalStat, HandleCriticalPercentChanged);
            _statCompo.UnSubscribeStat(criticalDamageStat, HandleCriticalDamagePercentChanged);
        }

        private void HandleCriticalPercentChanged(StatSO stat, float currentValue, float previousValue) =>
            _criticalPercent = currentValue;

        private void HandleCriticalDamagePercentChanged(StatSO stat, float currentValue, float previousValue) =>
            _criticalDamagePercent = currentValue;

        public virtual DamageContext GetDamageContext(StatSO damageStat, AttackDataSO attackData, IAttackSource source,
            IAttackable attacker, out bool isCritical, bool isSelfKnockback = false,
            float knockbackXDir = 0f, SoulType attackerType = SoulType.NONE, Color color = default)
        {
            StatSO realStat = _statCompo.GetStat(damageStat);
            Debug.Assert(realStat != null, $"stat is null : {damageStat}");
            
            int baseDamage = Mathf.RoundToInt(realStat.Value);

            return GetDamageContext(baseDamage, attackData, source, attacker, out isCritical, 
                isSelfKnockback, knockbackXDir, attackerType, color);
        }
        
        public virtual DamageContext GetDamageContext(int baseDamage, AttackDataSO attackData, IAttackSource source,
            IAttackable attacker, out bool isCritical, bool isSelfKnockback = false,
            float knockbackXDir = 0f, SoulType attackerType = SoulType.NONE, Color color = default)
        {
            isCritical = Random.value < _criticalPercent;

            if (isCritical)
                baseDamage = Mathf.RoundToInt(baseDamage * _criticalDamagePercent);
            
            DamageContext context = new DamageContext(baseDamage, source, attacker, attackData,
                isSelfKnockback, knockbackXDir, isCritical, attackerType, color);
            
            OnBeforeDamageCalculate?.Invoke(context);

            return context;
        }
    }
}