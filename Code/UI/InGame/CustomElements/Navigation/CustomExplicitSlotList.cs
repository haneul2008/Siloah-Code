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
        private Dictionary<Selectable, CustomNaviSlot> _slotsBySelectable;

        protected override bool IncludeInactiveSlots => true;

        public bool TryGetOriginalNavigation(CustomNaviSlot slot, out Navi navigation)
        {
            if (_originalNavis != null && _originalNavis.TryGetValue(slot, out navigation))
                return true;

            navigation = default;
            return false;
        }

        protected override void Initialize()
        {
            base.Initialize();
            _originalNavis = slots.ToDictionary(x => x, x => x.GetNavigation());
            _slotsBySelectable = slots
                .Where(x => x.Selectable != null)
                .ToDictionary(x => x.Selectable, x => x);
        }

        protected override void UpdateNavigation()
        {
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

        private void SetNavigation(Selectable nav, CustomNaviSlot slot, NavigateDirection dir)
        {
            slot.SetNavigationTarget(FindNextActiveTarget(nav, dir), dir);
        }

        private Selectable FindNextActiveTarget(Selectable target, NavigateDirection direction)
        {
            var visited = new HashSet<CustomNaviSlot>();

            while (target != null)
            {
                if (target.IsInteractable())
                    return target;

                if (!_slotsBySelectable.TryGetValue(target, out var inactiveSlot) ||
                    !visited.Add(inactiveSlot) ||
                    !_originalNavis.TryGetValue(inactiveSlot, out var navigation))
                {
                    return null;
                }

                target = GetNavigationTarget(navigation, direction);
            }

            return null;
        }

        private static Selectable GetNavigationTarget(Navi navigation, NavigateDirection direction)
        {
            return direction switch
            {
                NavigateDirection.Up => navigation.selectOnUp,
                NavigateDirection.Down => navigation.selectOnDown,
                NavigateDirection.Left => navigation.selectOnLeft,
                NavigateDirection.Right => navigation.selectOnRight,
                _ => null
            };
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
