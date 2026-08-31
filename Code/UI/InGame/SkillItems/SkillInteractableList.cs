using System;
using System.Linq;
using Code.Skills.Core;
using UnityEngine.UI;

namespace Code.UI.InGame.SkillItems
{
    public class SkillInteractableList : SkillList<SkillInteractableItem>
    {
        public Selectable FirstSelectable
        {
            get
            {
                var target = skillList.FirstOrDefault(x=>x.SkillData != null && x.SkillData.skillData != null);
                return target == null ? null : target.PointerHandler;
            }
        }

        public Action<SkillKeyMatchData> OnSkillFocus;
        protected override void Awake()
        {
            base.Awake();
            foreach (var skill in skillList)
            {
                skill.OnFocus += HandleSkillFocus;
            }
        }

        private void OnDestroy()
        {
            foreach (var skill in   skillList)
            {
                skill.OnFocus -= HandleSkillFocus;
            }
        }

        private void HandleSkillFocus(SkillKeyMatchData obj) => OnSkillFocus?.Invoke(obj);
    }
}
