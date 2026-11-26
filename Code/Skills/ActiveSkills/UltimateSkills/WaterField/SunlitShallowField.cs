using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Modules;
using Code.Players.Modules;
using Code.Skills.Passives.Base;
using Code.Skills.Passives.Impl;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField
{
    public class SunlitShallowField : WaterField
    {
        [SerializeField] private PassiveDataSO lightPassiveData;
        [SerializeField] private AttackDataSO[] targetAttacks;

        private PlayerSkillManagement _skillManagerment; //인터페이스로 추상화

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            _skillManagerment = Owner.GetModule<PlayerSkillManagement>();
        }

        protected override void OnTargetEnter(ModuleOwner target)
        {
            base.OnTargetEnter(target);

            if (target != Owner) return;

            LightPassive lightPassive = _skillManagerment.GetSkillLogic(lightPassiveData) as LightPassive;

            foreach (var attackData in targetAttacks)
                lightPassive.AddBurstTarget(attackData);
        }

        protected override void OnTargetExit(ModuleOwner target)
        {
            base.OnTargetExit(target);

            if (target != Owner) return;

            LightPassive lightPassive = _skillManagerment.GetSkillLogic(lightPassiveData) as LightPassive;

            foreach (var attackData in targetAttacks)
                lightPassive.RemoveBurstTarget(attackData);
        }
    }
}