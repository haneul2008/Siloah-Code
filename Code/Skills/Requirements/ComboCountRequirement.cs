using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Requirements
{
    [Serializable]
    public class ComboCountRequirement : ISkillCondition, ICloneable
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] private int needComboCount;

        public object Clone() => MemberwiseClone();

        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType)
        {
            failType = _comboManager.ComboCount >= needComboCount
                ? SkillUseFailType.NONE
                : SkillUseFailType.COMBO_COUNT;
            return failType == SkillUseFailType.NONE;
        }
    }
}
