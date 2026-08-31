using System.Collections.Generic;
using Code.Utility;
using UnityEngine;

namespace Code.Skills.Core
{
    [CreateAssetMenu(fileName = "Skill data list", menuName = "SO/Skill/List", order = 0)]
    public class SkillDataListSO : ScriptableObject
    {
        public List<SkillDataSO> values = new List<SkillDataSO>();

#if UNITY_EDITOR
        [ContextMenu("Find all skill data")]
        private void FindAllSkillData()
        {
            values = EditorAssetsFinder.GetAllAssetsOfType<SkillDataSO>();
        }
#endif
    }
}