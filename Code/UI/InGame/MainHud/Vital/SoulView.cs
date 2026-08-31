using System.Collections.Generic;
using Code.UI.Interface;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Vital
{
    public class SoulView : ViewBase
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private SoulIcons soulIcons;
        [SerializeField] private SkillTimer skillTimer;

        protected override List<IUIBindable> InitializeBindables()
        {
            var list = base.InitializeBindables();
            list.Add(soulIcons);
            soulIcons.OnNeedToShow += HandleOnNeedToShow;
            list.Add(skillTimer);
            return list;
        }

        private void HandleOnNeedToShow(bool obj)
        {
            canvas.enabled = obj;
        }
    }
}