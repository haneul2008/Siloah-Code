using System.Collections.Generic;
using Code.Combat;
using Code.Entities.Modules;
using Code.Modules;
using Code.Summons.Explosions;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.VortexSkills
{
    public class VortexExplosion : Explosion
    {
        [SerializeField] private float pullPower = 1f;
        
        protected override void AfterExplosion(HashSet<IDamageable> hits)
        {
            base.AfterExplosion(hits);

            foreach (IDamageable damageable in hits)
            {
                if (damageable is ModuleOwner owner == false) continue;
                
                Vector3 targetPos = owner.transform.position;
                Vector3 selfPos = transform.position;
                float power = Vector3.Distance(targetPos, selfPos) * pullPower;
                
                EntityMovement movement = owner.GetModule<EntityMovement>();
                Vector3 dir = (selfPos - targetPos).normalized;
                Vector3 velocity = dir * power;
                movement.Knockback(velocity, false);
            }
        }
    }
}