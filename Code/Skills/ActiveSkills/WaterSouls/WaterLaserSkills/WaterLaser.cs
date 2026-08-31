using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Skills.Core;
using Code.Statuses;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.WaterLaserSkills
{
    public class WaterLaser : SkillSummon<WaterLaserSkillDataSO>, IAttackable
    {
        public Transform AttackerTrm => Owner.transform;

        [SerializeField] private PlayParticleVFX effect;
        [SerializeField] private DamageCaster damageCaster;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);
            
            effect.PlayVFX(transform.position, Quaternion.identity);
            
            damageCaster.StartCasting();
            
            if (damageCaster.CastDamage(_castedData.damageCasterData, _damageContext, 
                    out HashSet<IDamageable> damageables) == false) return;

            foreach (IDamageable damageable in damageables)
            {
                if(damageable is IStatusHandler statusHandler)
                    statusHandler.ApplyStatus(_castedData.slowStatusPayLoad);
            }
        }

        public override void Release()
        {
            base.Release();
            
            Destroy(gameObject);
        }
    }
}