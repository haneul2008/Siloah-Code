using System.Collections.Generic;
using Code.Entities.StatSystem;
using UnityEngine;

namespace Code.Skills.Core
{
    [CreateAssetMenu(fileName = "SkillData", menuName = "SO/Skill/SkillDataSO", order = 0)]
    public class ActiveSkillDataSO : SkillDataSO
    {
        public float cooldown;
        public bool isCancelOnHit = true;

        [SerializeReference, SubclassSelector] public List<ISkillAction> costConsumptions;
        [Range(0, 100)] public int needCostValue;

        [SerializeReference, SubclassSelector] public List<ISkillCondition> requirements;
    }
}