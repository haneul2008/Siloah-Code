using System;
using System.Collections.Generic;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Skills.Passives.Base;
using UnityEngine;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class StatPassiveLogic : PassiveLogic
    {
        [SerializeField] private List<StatPair> targetStats;
        [SerializeField] private string modifierKey;
        
        public override void Equip(ModuleOwner target)
        {
            EntityStatCompo statCompo = target.GetModule<EntityStatCompo>();

            if(statCompo == null) return;
            
            foreach (StatPair pair in targetStats)
            {
                float value = pair.isMultiplier ? statCompo.GetStat(pair.stat).Value * pair.value : pair.value;
                statCompo.AddModifier(pair.stat, modifierKey, value);
            }
        }

        public override void UnEquip(ModuleOwner target)
        {
            EntityStatCompo statCompo = target.GetModule<EntityStatCompo>();

            if(statCompo == null) return;
            
            foreach (StatPair pair in targetStats)
            {
                statCompo.RemoveModifier(pair.stat, modifierKey);
            }
        }
    }
}