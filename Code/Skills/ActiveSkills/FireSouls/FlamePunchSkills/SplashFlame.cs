using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Skills.Core;
using Code.Statuses;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlamePunchSkills
{
    public class SplashFlame : SkillSummon<FlamePunchSkillDataSO>, IAttackable
    {
        public Transform AttackerTrm => transform;
        
        [SerializeField] private PlayParticleVFX effect;
        [SerializeField] private DamageCaster damageCaster;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            effect.PlayVFX(transform.position, transform.rotation);
            damageCaster.CastDamage(_castedData.splashFlameCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            foreach (IDamageable damageable in hits)
            {
                if (damageable is IStatusHandler statusHandler)
                    statusHandler.ApplyStatus(_castedData.ignitePayLoad);
            }
        }
    }
}