using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Modules;
using Code.Summons.Projectiles;
using UnityEngine;

namespace Code.Contexts.Projectiles
{
    public class ProjectileContext : CombatSummonContext
    {
        public Vector3 Dir { get; private set; }

        public ProjectileContext(ModuleOwner owner, Vector3 position, Vector3 rotation
            , IAttackSource source, Vector3 dir)
            : base(owner, position, rotation, source)
        {
            Dir = dir;
        }
    }
}