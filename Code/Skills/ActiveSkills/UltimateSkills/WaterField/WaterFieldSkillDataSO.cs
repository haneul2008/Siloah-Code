using Code.Entities.StatSystem;
using Code.Modules;
using Code.Skills.Core;
using Code.Statuses;
using System;
using System.Collections;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.UltimateSkills.WaterField
{
    public enum FieldExitPolicy
    {
        RemoveStatus,
        KeepStatus
    }

    [Serializable]
    public struct StatusFieldEffect
    {
        public FieldExitPolicy exitPolicy;
        public StatusPayLoad payload;
    }

    [Serializable]
    public struct FieldEffects
    {
        public StatPair[] targetStats;
        public StatusFieldEffect[] targetStatuses;
    }

    [CreateAssetMenu(fileName = "Water field skill data", menuName = "SO/Skill/Ultimate/WaterFieldSkillData", order = 0)]
    public class WaterFieldSkillDataSO : ActiveSkillDataSO
    {
        public GameObject fieldPrefab;
        public FieldEffects ownerFieldEffects;
        public FieldEffects targetFieldEffects;
        public float duration;

        public FieldEffects GetFieldEffects(ModuleOwner target, ModuleOwner owner)
        {
            if(target == owner)
                return ownerFieldEffects;
            else
                return targetFieldEffects;
        }
    }
}
