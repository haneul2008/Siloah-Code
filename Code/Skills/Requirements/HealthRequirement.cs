using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Requirements
{
    [Serializable]
    public class HealthRequirement : ISkillCondition
    {
        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType)
        {
            ActiveSkillDataSO activeData = skillData as ActiveSkillDataSO;
            HealthModule healthModule = owner.GetModule<HealthModule>();

            Debug.Assert(activeData != null, "skillData is not ActiveSkillDataSO");
            Debug.Assert(healthModule != null, $"Health module is not found: {owner.name}");

            //조건
            failType = activeData.needCostValue < healthModule.CurrentHealth
                ? SkillUseFailType.NONE
                : SkillUseFailType.HEALTH;
            return failType == SkillUseFailType.NONE;
        }
    }
}