using Code.Souls.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Skills.Core
{
    [CreateAssetMenu(fileName = "Skill combination data", menuName = "SO/Skill/CombinationData", order = 0)]
    public class SkillCombinationDataSO : ScriptableObject
    {
        public ElementType firstElement;
        public ElementType secondElement;
        public SkillDataSO combinationSkill;

        public bool TryGetSkill(SoulDataSO first, SoulDataSO second, out SkillDataSO resultSkill)
        {
            bool isEqual = (first.elementType == firstElement && second.elementType == secondElement) 
                           || (first.elementType == secondElement && second.elementType == firstElement);
            resultSkill = isEqual ? combinationSkill : null;
            return isEqual;
        }
    }
}