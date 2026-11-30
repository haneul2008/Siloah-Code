using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.TeleportSkills;
using Code.Skills.Core;
using Code.Statuses;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.ActiveSkills.UltimateSkills.ComboSlashSkills
{
    //임시 나중에 리팩토링
    public class ComboPunch : SkillSummon<ComboSlashContext, ComboSlashSkillDataSO>, IAttackable
    {
        [Inject] private ComboManager _comboManager;

        public UnityEvent OnPunchEvent;
        
        public Transform AttackerTrm => transform;

        [SerializeField] private RepeatEffect effect;
        [SerializeField] private DamageCaster damageCaster;

        private ComboSlashStep _currentStep;
        
        public override void Initialize()
        {
            base.Initialize();

            effect.OnEffectPlay += HandleEffectPlay;
        }

        public override void Release()
        {
            effect.OnEffectPlay -= HandleEffectPlay;
            effect.StopVFX();
            
            base.Release();
        }

        private void HandleEffectPlay()
        {
            damageCaster.StartCasting();
            damageCaster.CastDamage(_currentStep.damageCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            if(hits.Count > 0)
                _comboManager.AddCombo();

            foreach (IDamageable hit in hits)
            {
                foreach (StatusPayLoad payLoad in _currentStep.statusPayLoads)
                {
                    if (hit is IStatusHandler statusHandler) 
                        statusHandler.ApplyStatus(payLoad);
                }
            }
            
            OnPunchEvent?.Invoke();
        }

        public override void SetUp(ComboSlashContext context)
        {
            base.SetUp(context);

            _currentStep = context.ComboSlashStep;
            effect?.PlayVFX(transform.position, transform.rotation);
        }
    }
}