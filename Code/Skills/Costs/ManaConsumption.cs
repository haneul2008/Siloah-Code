using System;
using Code.ManaSystem;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Costs
{
    [Serializable]
    public class ManaConsumption : ISkillAction
    {
        public void Execute(ModuleOwner owner, SkillDataSO skillData)
        {
            ActiveSkillDataSO activeData = skillData as ActiveSkillDataSO;
            ManaModule manaModule = owner.GetModule<ManaModule>();
            
            Debug.Assert(activeData != null, "skillData is not ActiveSkillDataSO");
            Debug.Assert(manaModule != null, $"Mana module is not found: {owner.name}");
            
            manaModule.UsedManaValue(skillData.soulType, activeData.needCostValue);
        }
    }
}