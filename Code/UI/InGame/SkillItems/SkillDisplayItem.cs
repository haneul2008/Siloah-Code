using Code.Skills.Core;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.SkillItems
{
    public class SkillDisplayItem : SkillItem
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private TextMeshProUGUI nameText;

        public override void SetSkill(SkillKeyMatchData skillData)
        {
            base.SetSkill(skillData);
            if (skillData != null) nameText.text = skillData.skillData.DisplayName;
        }

        protected override void SetEmpty(bool empty)
        {
            if (empty)
                element.AddState(UIStringKeys.HideKey).Forget();
            else
                element.RemoveState(UIStringKeys.HideKey).Forget();
        }
    }
}