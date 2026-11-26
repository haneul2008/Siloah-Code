using System.Collections.Generic;
using Code.Entities.StatSystem;
using Code.Souls.Core;
using UnityEngine;

namespace Code.Skills.Core
{
    [CreateAssetMenu(fileName = "SkillData", menuName = "SO/Skill/SkillDataSO", order = 0)]
    public class ActiveSkillDataSO : SkillDataSO
    {
        [Tooltip("데미지와 방패 판정에 사용할 신/악마 속성. 비용에 사용하는 soulType과 별도로 설정합니다.")]
        public SoulType attackerSoulType;

        public float cooldown;
        public bool isCancelOnHit = true;

        [SerializeReference, SubclassSelector] public List<ISkillAction> costConsumptions;
        [Range(0, 100)] public int needCostValue;

        [SerializeReference, SubclassSelector] public List<ISkillCondition> requirements;
    }
}