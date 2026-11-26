using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Effects;
using Code.Skills.Core;
using DG.Tweening;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlameImpactSkill
{
    public class FlameImpactSkill : ActiveSkill<FlameImpactSkillDataSO>, IAttackable
    {
        public Transform AttackerTrm => _entity.transform;

        [SerializeField] private Transform impactTrm;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private PlayParticleVFX effect;
        
        protected override void ExecuteSkill()
        {
            DamageContext context = CalculateDamage(_castedData.attackData, this, out _);
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(_castedData.damageCasterData, context, out _);

            effect.PlayVFX(impactTrm.position, _entity.transform.rotation);
            
            DoEndSkill(_castedData.duration);
        }
    }
}