using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Effects;
using Code.Skills.Core;
using Code.Statuses;
using DG.Tweening;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlameSlashSkills
{
    public class FlameSlashSkill : ActiveSkill<FlameSlashSkillDataSO>, IAttackable
    {
        public Transform AttackerTrm => _entity.transform;
        
        [SerializeField] private PlayParticleVFX slashEffect;
        [SerializeField] private DamageCaster damageCaster;
        
        protected override void ExecuteSkill()
        {
            slashEffect.PlayVFX(slashEffect.transform.position, transform.rotation);

            CastDamageAndApplyStatus();

            DoEndSkill(_castedData.slashDuration);
        }

        private void CastDamageAndApplyStatus()
        {
            DamageContext dmgContext = CalculateDamage(_castedData.attackData, this, out _);
            damageCaster.StartCasting();
            
            if(damageCaster.CastDamage(_castedData.damageCasterData, dmgContext, 
                   out HashSet<IDamageable> damageables) == false) return;

            foreach (IDamageable damageable in damageables)
            {
                if(damageable is IStatusHandler statusHandler)
                    statusHandler.ApplyStatus(_castedData.ignitePayLoad);
            }
        }
    }
}