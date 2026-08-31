using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using UnityEngine;

namespace Code.Contexts.Combats
{
    public class DamageContext : IDamageContext, IKnockbackContext
    {
        public int BaseDamage { get; set; }
        public float DamageMultiplier { get; set; }
        public float DamageAdder { get; set; }
        public HashSet<Func<IDamageable, float>> DamageModifiers { get; set; }
        public IAttackSource Source { get; private set; }
        public IAttackable Attacker { get; set; }
        public AttackDataSO AttackData { get; private set; }
        public bool IsCritical { get; set; }

        public float KnockbackXDir { get; private set; }
        public bool IsSelfKnockback { get; private set; }
        public float KnockbackMultiplier { get; set; }

        public DamageContext(
            int damage, IAttackSource source, IAttackable attacker, AttackDataSO attackData,
            bool isSelfKnockback = false, float knockbackXDir = 0, bool isCritical = false)
        {
            BaseDamage = damage;
            Source = source;
            Attacker = attacker;
            IsSelfKnockback = isSelfKnockback;
            KnockbackXDir = knockbackXDir;
            IsCritical = isCritical;
            AttackData = attackData;

            DamageMultiplier = attackData.damageMultiplier;
            DamageAdder = attackData.damageIncrease;
            
            KnockbackMultiplier = 1f;
            
            DamageModifiers = new HashSet<Func<IDamageable, float>>();
        }

        public void ReplaceAttackData(AttackDataSO attackData)
        {
            if (attackData == null)
            {
                Debug.LogError("Attack data is null");
                return;
            }

            // Preserve modifiers that other passives have already applied to this context.
            float damageMultiplierModifier = DamageMultiplier - AttackData.damageMultiplier;
            float damageAdderModifier = DamageAdder - AttackData.damageIncrease;

            AttackData = attackData;
            DamageMultiplier = attackData.damageMultiplier + damageMultiplierModifier;
            DamageAdder = attackData.damageIncrease + damageAdderModifier;
        }
    }
}
