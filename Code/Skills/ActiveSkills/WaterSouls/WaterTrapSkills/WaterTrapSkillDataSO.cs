using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Utility.Properties;
using System.Collections;
using Code.Combat;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.WaterSouls.WaterTrapSkills
{
    [CreateAssetMenu(fileName = "Water trap skill data", menuName = "SO/Skill/WaterTrapSkill", order = 0)]
    public class WaterTrapSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }

        public PoolItemSO[] trapItems;
        public float[] trapSpeeds;
        public PropertyDataSO trapSpeedParam;
        public float maxTrapCount;
        public float trapDuration;
    }
}
