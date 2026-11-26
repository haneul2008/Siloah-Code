using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;

namespace Code.Contexts.Combats
{
    public interface IDamageContext : IContext
    {
        public int BaseDamage { get; set; }
        public float DamageMultiplier { get; }
        public float DamageAdder { get; }
        public HashSet<Func<IDamageable, float>> DamageModifiers { get; }
        
        public IAttackSource Source { get; } //데미지의 출처(스킬이나 플레이어 등)
        public IAttackable Attacker { get; } //직접적으로 데미지를 받은 오브젝트(투사체 등)                                           
        
        public AttackDataSO AttackData { get; }
        public bool IsCritical { get; }
    }
}