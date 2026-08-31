using System.Collections.Generic;
using System.Linq;
using Code.Skills.Core;
using Code.Souls.Core;
using UnityEngine;

namespace Code.UI.InGame.SkillItems
{
    public class SkillList<T> : MonoBehaviour where T : SkillItem
    {
        [SerializeField] protected List<T> skillList;
        protected Dictionary<SkillKeyType, T> skillItemDict;

        protected virtual void Awake()
        {
            skillItemDict = skillList.ToDictionary(x => x.TargetType);
        }
        public void SetSoul(SoulDataSO data)
        {
            BindSkills(data);
        }
        private void BindSkills(SoulDataSO data)
        {
            var skillDict = data.skills.ToDictionary(x => x.keyType);
            foreach (var item in skillItemDict)
            {
                if (skillDict.TryGetValue(item.Key, out var skill) && skill.skillData)
                {
                    item.Value.SetSkill(skill);
                }
                else
                {
                    item.Value.SetSkill(default);
                }
            }
        }
    }
}