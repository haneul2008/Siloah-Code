using System;
using Code.Modules;
using Code.Players.Modules;
using Code.Skills.Core;
using Code.Skills.Passives.Base;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class SkillEnhancePassive : PassiveLogic
    {
        [SerializeField] private SkillKeyType skillKeyType = SkillKeyType.PASSIVE_SKILL;
        [SerializeField] private float enhancementMultiplier = 1.5f;
        
        public override void Equip(ModuleOwner target)
        {
            GetEnhanceable(target)?.Enhance(enhancementMultiplier);
        }

        public override void UnEquip(ModuleOwner target)
        {
            GetEnhanceable(target)?.Rollback();
        }

        private IEnhanceable GetEnhanceable(ModuleOwner owner)
        {
            PlayerSkillManagement management = owner.GetModule<PlayerSkillManagement>();
            Skill skill = management.GetEquipSkill<Skill>(skillKeyType);
            
            return skill as IEnhanceable;
        }
    }
}