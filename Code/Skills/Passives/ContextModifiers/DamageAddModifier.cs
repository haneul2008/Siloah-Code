using System;
using Code.Contexts.Combats;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Passives.ContextModifiers
{
    [Serializable]
    public class DamageAddModifier : IContextModify<DamageContext>, IEnhanceable
    {
        [SerializeField] private int damageAdder;

        private int _currentDamageAdder;

        public DamageAddModifier()
        {
            _currentDamageAdder = damageAdder;
        }
        
        public void Modify(DamageContext context)
        {
            context.DamageAdder += _currentDamageAdder;
        }
            
        public void Enhance(float enhancementMultiplier)
        {
            _currentDamageAdder = Mathf.RoundToInt(damageAdder * enhancementMultiplier);
        }

        public void Rollback()
        {
            _currentDamageAdder = damageAdder;
        }
    }
}