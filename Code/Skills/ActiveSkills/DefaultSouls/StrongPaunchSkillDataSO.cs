using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls
{
    [CreateAssetMenu(fileName = "Strong paunch data", menuName = "SO/Skill/StrongPaunch", order = 0)]
    public class StrongPaunchSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set;  }
        [field: SerializeField] public bool IsPreInput { get; private set; }

        [ColorUsage(true, true)] public Color emissionColor;
        public DetectorDataSO damageCasterData;
        public MovementAttackDataSO attackData;
        public PropertyDataSO emissionProperty;
    }
}