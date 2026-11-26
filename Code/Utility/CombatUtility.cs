using System;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Utility
{
    public static class CombatUtility
    {
        public static int CalculateDamage(IDamageContext context, IDamageable damageable)
        {
            float multiplier = context.DamageMultiplier;
            foreach (Func<IDamageable, float> modifiers in context.DamageModifiers)
            {
                multiplier += modifiers?.Invoke(damageable) ?? 0;
            }

            return Mathf.RoundToInt(context.BaseDamage * multiplier + context.DamageAdder);
        }

        public static int CalculateDamageWithSoul(IDamageContext context, IDamageable damageable, SoulType targetSoulType)
        {
            int damage = CalculateDamage(context, damageable);
            
            if (context is not ISoulTypeContext soulTypeContext) return damage;

            SoulType attackerSoulType = soulTypeContext.AttackerSoulType;
            
            if (targetSoulType == SoulType.NONE || attackerSoulType == SoulType.NONE || attackerSoulType == SoulType.HYBRID) return damage;

            return targetSoulType == attackerSoulType ? damage : 0;
        }
    }
}