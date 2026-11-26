using System;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.Requirements
{
    [Serializable]
    public class AirStateRequirement : ISkillCondition
    {
        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType)
        {
            EntityMovement movement = owner.GetModule<EntityMovement>();
            Debug.Assert(movement != null, $"movement is not found : {owner.name}");

            //만약 그라운드가 아니라면
            failType = !movement.IsForceCheckGround() ? SkillUseFailType.NONE : SkillUseFailType.AIR_STATE;
            return failType == SkillUseFailType.NONE;
        }
    }
}
