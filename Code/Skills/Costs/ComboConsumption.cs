using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Costs
{
    [Serializable]
    public class ComboConsumption : ISkillAction, ICloneable
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] private int comboCount;

        public object Clone() => MemberwiseClone();
        
        public void Execute(ModuleOwner owner, SkillDataSO skillData)
        {
            _comboManager.AddCombo(-comboCount);
        }
    }
}
