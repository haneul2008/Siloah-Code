using Code.Skills.Core;
using Code.UI.InGame.SkillItems;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public enum SkillDescriptionStyle
    {
        CG,
        CD,
        CP
    }

    public class SkillDesc : SkillDisplayItem
    {
        [SerializeField] private TextMeshProUGUI desc;
        [SerializeField] private SkillDescriptionStyle descriptionStyle = SkillDescriptionStyle.CP;

        public override void SetSkill(SkillKeyMatchData skillData)
        {
            base.SetSkill(skillData);
            if (skillData != null)
            {
                desc.text = GetStyledDescription(skillData.skillData, descriptionStyle);
            }
        }

        public static string GetStyledDescription(SkillDataSO skillData, SkillDescriptionStyle style)
        {
            var text = skillData.Description;
            if (string.IsNullOrEmpty(text) || !text.Contains("<style>"))
                return text;

            var styleName = style switch
            {
                SkillDescriptionStyle.CG => "cg",
                SkillDescriptionStyle.CD => "cd",
                _ => "cp"
            };

            return text.Replace("<style>", $"<style={styleName}>");
        }
    }
}
