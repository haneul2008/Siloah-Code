using System;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Requirements
{
    [Serializable]
    public class StandStateRequirement : ISkillCondition
    {
        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType)
        {
            EntityMovement movement = owner.GetModule<EntityMovement>();
            Debug.Assert(movement != null, $"movement is not found : {owner.name}");

            failType = !movement.IsMoving() ? SkillUseFailType.NONE : SkillUseFailType.STAND_STATE;
            return failType == SkillUseFailType.NONE;
        }
    }
}