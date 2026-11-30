using DependencyInjection.Runtime;
using Code.Combat;
using Code.Contexts.Summons;
using Code.Entities;
using Code.Modules;
using Code.Players.Modules;
using Code.Skills.ActiveSkills.DefaultSouls.DarknessSkills.ShadowSpawnSkills;
using Code.Skills.Core;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField.DeepOceanFieldSkills
{
    public class DeepOceanField : WaterField
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] private ActiveSkillDataSO shadowSpawnSkillData;

        private Entity _ownerEntity;
        private PlayerSkillManagement _skillManagerment; //인터페이스로 추상화
        private ShadowSpawnSkill _shadowSkill;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            _ownerEntity = Owner as Entity;
            Debug.Assert(_ownerEntity != null, $"Owner is not entity : {Owner}");

            _skillManagerment = Owner.GetModule<PlayerSkillManagement>();
        }

        protected override void OnTargetEnter(ModuleOwner target)
        {
            base.OnTargetEnter(target);

            if (target != Owner) return;

            _shadowSkill ??= _skillManagerment.GetSkillLogic(shadowSpawnSkillData) as ShadowSpawnSkill;
            _shadowSkill?.SetShadowInvincible(true);

            _ownerEntity.CanKnockback = false;
            _comboManager.IsPauseTimer = true;
        }

        protected override void OnTargetExit(ModuleOwner target)
        {
            base.OnTargetExit(target);

            if (target != Owner) return;

            _shadowSkill?.SetShadowInvincible(false);
            _ownerEntity.CanKnockback = true;
            _comboManager.IsPauseTimer = false;
        }
    }
}