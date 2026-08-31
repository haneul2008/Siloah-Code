using System;
using Code.Combat;
using Code.Contexts.Combats;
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
    }
}