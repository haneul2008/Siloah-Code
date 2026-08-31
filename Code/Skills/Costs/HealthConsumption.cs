using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Costs
{
    [Serializable]
    public class HealthConsumption : ISkillAction
    {
        public void Execute(ModuleOwner owner, SkillDataSO skillData)
        {
            ActiveSkillDataSO activeData = skillData as ActiveSkillDataSO;
            HealthModule healthModule = owner.GetModule<HealthModule>();
            
            Debug.Assert(activeData != null, "skillData is not ActiveSkillDataSO");
            Debug.Assert(healthModule != null, $"Health module is not found: {owner.name}");

            healthModule.AddHealth(-activeData.needCostValue);
        }
    }
}