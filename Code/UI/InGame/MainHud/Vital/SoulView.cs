using System.Collections.Generic;
using Code.UI.Interface;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Vital
{
    public class SoulView : ViewBase
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private SoulIcons soulIcons;
        [SerializeField] private SkillTimer[] skillTimers;

        protected override List<IUIBindable> InitializeBindables()
        {
            var list = base.InitializeBindables();
            list.Add(soulIcons);
            soulIcons.OnNeedToShow += HandleOnNeedToShow;
            soulIcons.UpdateSoulSwap += HandleUpdateSoulSwap;
            list.AddRange(skillTimers);
            return list;
        }

        private void HandleUpdateSoulSwap()
        {
            foreach (var skillTimer in skillTimers)
            {
                skillTimer.UpdateSkill();
            }
        }

        private void HandleOnNeedToShow(bool obj)
        {
            canvas.enabled = obj;
        }
    }
}