using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Statuses;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlameSlashSkills
{
    [CreateAssetMenu(fileName = "Flame slash skill data", menuName = "SO/Skill/FlameSlashSkillData", order = 0)]
    public class FlameSlashSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set;  }
        [field: SerializeField] public bool IsPreInput { get; private set; }

        public StatusPayLoad ignitePayLoad;
        public float slashDuration;
        public DetectorDataSO damageCasterData;
        public AttackDataSO attackData;
    }
}