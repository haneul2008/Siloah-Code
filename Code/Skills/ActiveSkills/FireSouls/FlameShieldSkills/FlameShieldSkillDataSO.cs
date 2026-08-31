using Code.Combat.KnockBacks;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Summons.Explosions;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Skills.ActiveSkills.FireSouls.FlameShieldSkills
{
    [CreateAssetMenu(fileName = "Flame shield skill data", menuName = "SO/Skill/FlameShield", order = 0)]
    public class FlameShieldSkillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }
        
        public GameObject shieldPrefab;
        public GameObject explosionPrefab;
        public ExplosionDataSO explosionData;
        public KnockBackDataSO ownerKnockBackData;
        public PropertyDataSO bottomMaskProperty;

        public float bottomMaskInitValue;
        public float bottomMaskTarget;
        public float bottomMaskingDuration;
        public float shieldDuration;
    }
}