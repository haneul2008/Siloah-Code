using System;
using Code.Skills.Core;
using Code.UI.Visual;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.SkillItems
{
    public class SkillDisplayItem : SkillItem
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private TextMeshProUGUI nameText;

        private SkillKeyMatchData _currentData;

        private void Awake()
        {
            if(_currentData == null) SetEmpty(true);
        }

        public override void SetSkill(SkillKeyMatchData skillData)
        {
            base.SetSkill(skillData);
            _currentData = skillData;
            if (skillData != null) nameText.text = skillData.skillData.DisplayName;
        }

        protected override void SetEmpty(bool empty)
        {
            if (empty)
            {
                // Hide editor placeholder content before the first frame renders.
                element.gameObject.SetActive(false);
            }
            else
            {
                element.gameObject.SetActive(true);
            }
        }
    }
}
