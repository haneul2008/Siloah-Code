using Code.Combat;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Skills.Core;
using Code.Skills.Passives.Base;
using Code.Statuses;
using System;
using UnityEngine;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class WaterPassive : PassiveLogic
    {
        [SerializeField] private StatusPayLoad sinkPayload;

        private DamageModule _damageModule;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _damageModule = owner.GetModule<DamageModule>();
        }

        protected override void OnActivate(ModuleOwner target)
        {
            _damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
        }

        protected override void OnDeactivate(ModuleOwner target)
        {
            _damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
        }

        private void HandleBeforeDamageCalculate(DamageContext context)
        {
            context.DamageModifiers.Add(HandleDamageModify);
        }

        private float HandleDamageModify(IDamageable damageable)
        {
            if (damageable is IStatusHandler statusHandler)
            {
                if (damageable is ModuleOwner owner && owner.GetModule<StatusModule>().Has(StatusType.GRAVITYSHIFT) == false)
                    statusHandler.ApplyStatus(sinkPayload);
            }

            return 0f;
        }
    }
}
