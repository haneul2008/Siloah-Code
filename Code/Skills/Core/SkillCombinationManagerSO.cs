using System.Collections.Generic;
using Code.Souls.Core;
using Code.Utility;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Skills.Core
{
    [CreateAssetMenu(fileName = "Skill combination manager", menuName = "SO/Skill/CombinationManager", order = 0)]
    [Provide(typeof(SkillCombinationManagerSO))]
    public class SkillCombinationManagerSO : ScriptableObject
    {
        public List<SkillCombinationDataSO> ultimates = new List<SkillCombinationDataSO>();

        public SkillDataSO GetUltBySouls(SoulDataSO first, SoulDataSO second)
        {
            if (first == null || second == null) return null;

            SkillDataSO result = null;

            foreach (SkillCombinationDataSO ultimate in ultimates)
            {
                if (ultimate.TryGetSkill(first, second, out result))
                    break;
            }

            return result;
        }


#if UNITY_EDITOR
        [ContextMenu("Find all combination data")]
        private void FindAllSkillData()
        {
            ultimates = EditorAssetsFinder.GetAllAssetsOfType<SkillCombinationDataSO>();
        }
#endif
    }
}
