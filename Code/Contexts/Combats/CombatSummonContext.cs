using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Modules;
using UnityEngine;

namespace Code.Contexts.Combats
{
    public class CombatSummonContext : SummonContext
    {
        public IAttackSource AttackSource { get; private set; }
        
        public CombatSummonContext(ModuleOwner owner, Vector3 position, Vector3 rotation, IAttackSource source) : base(owner, position, rotation)
        {
            AttackSource = source;
        }
    }
}