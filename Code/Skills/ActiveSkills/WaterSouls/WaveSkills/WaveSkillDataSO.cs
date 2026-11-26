using Code.Combat.Attacks;
using Code.Entities.FSM;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.WaveSkills
{
    [CreateAssetMenu(fileName = "Wave skill data", menuName = "SO/Skill/WaveSkillData", order = 0)]
    public class WaveSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }
        
        public GameObject wavePrefab;
        public AttackDataSO attackData;
        public LayerMask targetLayer;
        public float waveSpeed;
        public float transitionDuration;
        public float burstDelay;
        public float waveDuration;
    }
}
