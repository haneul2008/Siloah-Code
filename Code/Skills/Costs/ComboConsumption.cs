using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Costs
{
    [Serializable]
    public class ComboConsumption : ISkillAction
    {
        [SerializeField] private int comboCount;
        
        public void Execute(ModuleOwner owner, SkillDataSO skillData)
        {
            ComboManager.Instance.AddCombo(-comboCount);
        }
    }
}