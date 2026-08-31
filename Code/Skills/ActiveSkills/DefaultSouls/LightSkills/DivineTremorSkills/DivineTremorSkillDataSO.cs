using Code.Combat.Attacks;
using Code.Entities.FSM;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.DivineTremorSkills
{
    [CreateAssetMenu(fileName = "Divine tremor skill data", menuName = "SO/Skill/DivineTremorData", order = 0)]
    public class DivineTremorSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }

        [field: SerializeField] public StateDataSO StateData { get; private set; }

        [field: SerializeField] public bool IsPreInput { get; private set; }

        public GameObject damageObjectPrefab;
        public AttackDataSO attackData;
        public float duration;
    }
}