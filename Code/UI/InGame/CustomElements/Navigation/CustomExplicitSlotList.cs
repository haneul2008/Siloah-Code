using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Navi = UnityEngine.UI.Navigation;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomExplicitSlotList : CustomSlotList
    {
        private Dictionary<CustomNaviSlot, Navi> _originalNavis;

        protected override void Initialize()
        {
            base.Initialize();
            _originalNavis = slots.ToDictionary(x => x, x => x.GetNavigation());
        }

        protected override void UpdateNavigation()
        {
            Debug.Log("Updatetasdas");
            foreach (var slot in slots)
            {
                if (!slot.IsActive)
                {
                    slot.RemoveAllNavigation();
                    continue;
                }

                if (!_originalNavis.TryGetValue(slot, out var nav))
                {
                    continue;
                }

                SetNavigation(nav.selectOnUp, slot, NavigateDirection.Up);
                SetNavigation(nav.selectOnDown, slot, NavigateDirection.Down);
                SetNavigation(nav.selectOnLeft, slot, NavigateDirection.Left);
                SetNavigation(nav.selectOnRight, slot, NavigateDirection.Right);
            }
        }

        private static void SetNavigation(Selectable nav, CustomNaviSlot slot, NavigateDirection dir)
        {
            if (nav != null && nav.IsInteractable())
                slot.SetNavigationTarget(nav, dir);
            else
                slot.SetNavigationTarget(null, dir);
        }

        public override CustomNaviSlot GetVerticalSlot(int i, NavigateDirection toDir)
        {
            return slots.FirstOrDefault(x => x.IsActive);
        }

        public override CustomNaviSlot GetHorizontalSlot(int i, NavigateDirection toDir)
        {
            return slots.FirstOrDefault(x => x.IsActive);
        }
    }
}