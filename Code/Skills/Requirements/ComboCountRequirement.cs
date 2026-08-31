using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Requirements
{
    [Serializable]
    public class ComboCountRequirement : ISkillCondition
    {
        [SerializeField] private int needComboCount;

        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType)
        {
            failType = ComboManager.Instance.ComboCount >= needComboCount
                ? SkillUseFailType.NONE
                : SkillUseFailType.COMBO_COUNT;
            return failType == SkillUseFailType.NONE;
        }
    }
}