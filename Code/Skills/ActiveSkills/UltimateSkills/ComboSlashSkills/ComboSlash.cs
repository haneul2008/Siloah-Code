using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Skills.Core;
using Code.Skills.Passives.ContextModifiers;
using Code.Statuses;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.ActiveSkills.UltimateSkills.ComboSlashSkills
{
    public class ComboSlash : SkillSummon<ComboSlashContext, ComboSlashSkillDataSO>, IAttackable
    {
        [Inject] private ComboManager _comboManager;

        public UnityEvent OnAttackSuccessEvent;

        public Transform AttackerTrm => transform;

        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private PlayParticleVFX effect;

        public override void SetUp(ComboSlashContext context)
        {
            base.SetUp(context);

            foreach (IContextModify<DamageContext> modifier in context.ComboSlashStep.modifiers)
            {
                modifier.Modify(context.DamageContext);
            }

            effect?.PlayVFX(transform.position, transform.rotation);

            damageCaster.CastDamage(context.ComboSlashStep.damageCasterData, _damageContext,
                out HashSet<IDamageable> hits);

            if (hits.Count == 0) return;

            _comboManager.AddCombo();

            foreach (IDamageable hit in hits)
            {
                foreach (StatusPayLoad payLoad in context.ComboSlashStep.statusPayLoads)
                {
                    if (hit is IStatusHandler statusHandler)
                        statusHandler.ApplyStatus(payLoad);
                }
            }

            OnAttackSuccessEvent?.Invoke();
        }

        public override void Release()
        {
            effect.StopVFX();
            
            base.Release();
        }
    }
}