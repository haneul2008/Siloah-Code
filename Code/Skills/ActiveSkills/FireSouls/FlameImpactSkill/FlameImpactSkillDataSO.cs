using Code.Combat.Attacks;
using Code.Detectors.Datas;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlameImpactSkill
{
    [CreateAssetMenu(fileName = "Flame impact skill data", menuName = "SO/Skill/FlameImpactSkillData", order = 0)]
    public class FlameImpactSkillDataSO : ActiveSkillDataSO
    {
        public DetectorDataSO damageCasterData;
        public AttackDataSO attackData;
        public float duration;
    }
}