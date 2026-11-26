using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Contexts.Combats
{
    public class DamageContext : IDamageContext, IKnockbackContext, ISoulTypeContext, IDamageTextContext
    {
        public int BaseDamage { get; set; }
        public float DamageMultiplier { get; set; }
        public float DamageAdder { get; set; }
        public HashSet<Func<IDamageable, float>> DamageModifiers { get; private set; }
        public IAttackSource Source { get; private set; }
        public IAttackable Attacker { get; set; }
        public AttackDataSO AttackData { get; private set; }
        public Color ForceColor { get; set; }
        public bool IsCritical { get; set; }
        
        public bool UseCompactHitReaction { get; set; }

        public float KnockbackXDir { get; private set; }
        public bool IsSelfKnockback { get; private set; }
        public float KnockbackMultiplier { get; set; }
        
        public SoulType AttackerSoulType { get; private set; }

        public DamageContext(
            int damage, IAttackSource source, IAttackable attacker, AttackDataSO attackData,
            bool isSelfKnockback = false, float knockbackXDir = 0, bool isCritical = false, SoulType attackerType = SoulType.NONE, Color forceColor = default)
        {
            BaseDamage = damage;
            Source = source;
            Attacker = attacker;
            IsSelfKnockback = isSelfKnockback;
            KnockbackXDir = knockbackXDir;
            IsCritical = isCritical;
            AttackData = attackData;

            ForceColor = forceColor;

            DamageMultiplier = attackData.damageMultiplier;
            DamageAdder = attackData.damageIncrease;
            
            KnockbackMultiplier = 1f;

            AttackerSoulType = attackerType;
            
            DamageModifiers = new HashSet<Func<IDamageable, float>>();
        }

        public void ReplaceAttackData(AttackDataSO attackData)
        {
            if (attackData == null)
            {
                Debug.LogError("Attack data is null");
                return;
            }

            float damageMultiplierModifier = DamageMultiplier - AttackData.damageMultiplier;
            float damageAdderModifier = DamageAdder - AttackData.damageIncrease;

            AttackData = attackData;
            DamageMultiplier = attackData.damageMultiplier + damageMultiplierModifier;
            DamageAdder = attackData.damageIncrease + damageAdderModifier;
        }
    }
}
