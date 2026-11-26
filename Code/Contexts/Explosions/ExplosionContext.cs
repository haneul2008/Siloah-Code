using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Modules;
using Code.Summons.Explosions;
using UnityEngine;

namespace Code.Contexts.Explosions
{
    public class ExplosionContext : CombatSummonContext
    {
        public ExplosionContext(ModuleOwner owner, Vector3 position, Vector3 rotation, IAttackSource source) : base(owner, position, rotation, source)
        {
        }
    }
}