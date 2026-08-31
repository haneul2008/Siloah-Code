using System;
using Code.ManaSystem;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Requirements
{
    [Serializable]
    public class ManaRequirement : ISkillCondition
    {
        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType)
        {
            ActiveSkillDataSO activeData = skillData as ActiveSkillDataSO;
            ManaModule manaModule = owner.GetModule<ManaModule>();

            Debug.Assert(activeData != null, "skillData is not ActiveSkillDataSO");
            Debug.Assert(manaModule != null, $"Mana module is not found: {owner.name}");

            //조건
            failType = activeData.needCostValue <= manaModule.GetSoulManaValue(activeData.soulType)
                ? SkillUseFailType.NONE
                : SkillUseFailType.MANA;
            return failType == SkillUseFailType.NONE;
        }
    }
}