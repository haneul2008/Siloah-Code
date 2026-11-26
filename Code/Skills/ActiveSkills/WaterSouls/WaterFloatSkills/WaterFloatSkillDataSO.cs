using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Assets.Code.Skills.ActiveSkills.WaterSouls.WaterFloatSkills
{
    [CreateAssetMenu(fileName = "Water float skill data", menuName = "SO/Skill/WaterFloatSkill", order = 0)]
    public class WaterFloatSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }

        public PoolItemSO effectItem;
        public AttackDataSO attackData;
        public DetectorDataSO casterData;
        public float floatDuration;
    }
}