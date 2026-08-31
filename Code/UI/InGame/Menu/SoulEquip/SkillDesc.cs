using Code.Skills.Core;
using Code.UI.InGame.SkillItems;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SkillDesc : SkillDisplayItem
    {
        [SerializeField] private TextMeshProUGUI desc;
        public override void SetSkill(SkillKeyMatchData skillData)
        {
            base.SetSkill(skillData);
            if(skillData != null) desc.text = skillData.skillData.Description;
        }
    }
}