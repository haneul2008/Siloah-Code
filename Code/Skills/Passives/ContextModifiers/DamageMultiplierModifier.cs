using System;
using Code.Contexts.Combats;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Passives.ContextModifiers
{
    [Serializable]
    public class DamageMultiplierModifier : IContextModify<DamageContext>, IEnhanceable
    {
        [SerializeField] private float damageModifier;
        
        private float _prevMultiplier;
        
        public void Modify(DamageContext context)
        {
            context.DamageMultiplier *= damageModifier;
        }

        public void Enhance(float enhancementMultiplier)
        {
            _prevMultiplier = damageModifier;
            damageModifier *= enhancementMultiplier;
        }

        public void Rollback() => damageModifier = _prevMultiplier;
    }
}