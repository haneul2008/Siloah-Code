using System.Linq;
using UnityEngine;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomVerticalSlotList : CustomSlotList
    {
        protected override void Initialize()
        {
            base.Initialize();
            if(inversedChildren) slots.Reverse();
        }

        protected override void UpdateNavigation()
        {
            foreach (var slot in slots)
            {
                slot.RemoveAllNavigation();
            }

            int firstSlotIndex = slots.Count;
            int lastSlotIndex = -1;
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (!slot.IsActive) continue;

                if (firstSlotIndex > i) firstSlotIndex = i;
                if (lastSlotIndex < i) lastSlotIndex = i;

                UpdateHorizontalNeighbor(i, NavigateDirection.Left);
                UpdateHorizontalNeighbor(i, NavigateDirection.Right);

                if (i <= 0) continue;
                var prevSlot = slots[i - 1];
                if (!prevSlot.IsActive) continue;
                prevSlot.SetNavigationTarget(slot.PointerHandler, NavigateDirection.Down);
                slot.SetNavigationTarget(prevSlot.PointerHandler, NavigateDirection.Up);
            }

            if (firstSlotIndex != slots.Count && neighbors.TryGetValue(NavigateDirection.Up, out var upNeighbor))
            {
                if (upNeighbor.IsActive && upNeighbor.DefaultSlot != null)
                    slots[firstSlotIndex]
                        .SetNavigationTarget(upNeighbor.DefaultSlot.PointerHandler, NavigateDirection.Up);
            }

            if (lastSlotIndex != -1 && neighbors.TryGetValue(NavigateDirection.Down, out var downNeighbor))
            {
                if (downNeighbor.IsActive && downNeighbor.DefaultSlot != null)
                    slots[lastSlotIndex].SetNavigationTarget(downNeighbor.DefaultSlot.PointerHandler,
                        NavigateDirection.Down);
            }
        }

        private void UpdateHorizontalNeighbor(int i, NavigateDirection dir)
        {
            var slot = slots[i];
            if (!neighbors.TryGetValue(dir, out var neighborList)) return;

            if (!neighborList.IsActive) return;

            var neighbor = neighborList.GetVerticalSlot(i, dir);
            if (neighbor.IsActive)
            {
                slot.SetNavigationTarget(neighbor.PointerHandler, dir);
            }
        }

        public override CustomNaviSlot GetVerticalSlot(int i, NavigateDirection toDir)
        {
            var targetIdx = Mathf.Min(i, slots.Count - 1);
            return slots[targetIdx];
        }

        public override CustomNaviSlot GetHorizontalSlot(int i, NavigateDirection toDir)
        {
            return toDir == NavigateDirection.Up ? slots.LastOrDefault(x => x.IsActive) : DefaultSlot;
        }
    }
}
