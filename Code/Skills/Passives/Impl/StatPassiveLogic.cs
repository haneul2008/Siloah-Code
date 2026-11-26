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
        
        protected override void OnActivate(ModuleOwner target)
        {
            EntityStatCompo statCompo = target.GetModule<EntityStatCompo>();

            if(statCompo == null) return;
            
            foreach (StatPair pair in targetStats)
            {
                if (pair.isMultiplier)
                    statCompo.AddPercentModifier(pair.stat, modifierKey, pair.value);
                else
                    statCompo.AddModifier(pair.stat, modifierKey, pair.value);
            }
        }

        protected override void OnDeactivate(ModuleOwner target)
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
