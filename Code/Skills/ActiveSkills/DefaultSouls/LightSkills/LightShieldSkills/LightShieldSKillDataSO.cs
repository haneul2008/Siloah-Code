using System.Collections.Generic;
using Code.Combat.Attacks;
using Code.Entities.FSM;
using Code.Skills.Core;
using Code.Statuses;
using Code.Utility.Properties;
using UnityEngine;

namespace Code.Skills.ActiveSkills.DefaultSouls.LightSkills.LightShieldSkills
{
    [CreateAssetMenu(fileName = "Light shield", menuName = "SO/Skill/LightShield", order = 0)]
    public class LightShieldSKillDataSO : ActiveSkillDataSO, IStateChangeable
    {
        public GameObject shieldPrefab;
        public float shieldUnfoldDuration;
        public float moveAmount;
        public float moveDuration;
        public PropertyDataSO dissolveProperty;
        public float dissolveDuration;
        public AttackDataSO attackData;
        public List<StatusPayLoad> statusPayloads;
        
        [field: SerializeField] public StateChangeCondition Condition { get; private set; }
        [field: SerializeField] public StateDataSO StateData { get; private set; }
        [field: SerializeField] public bool IsPreInput { get; private set; }
    }
}