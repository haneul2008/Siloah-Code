using System.Linq;
using UnityEngine;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomHorizontalSlotList : CustomSlotList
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

                UpdateVerticalNeighbor(i, NavigateDirection.Up);
                UpdateVerticalNeighbor(i, NavigateDirection.Down);

                if (i <= 0) continue;
                var prevSlot = slots[i - 1];
                if (!prevSlot.IsActive) continue;
                prevSlot.SetNavigationTarget(slot.PointerHandler, NavigateDirection.Right);
                slot.SetNavigationTarget(prevSlot.PointerHandler, NavigateDirection.Left);
            }

            if (firstSlotIndex != slots.Count && neighbors.TryGetValue(NavigateDirection.Right, out var rNeighbor))
            {
                if (rNeighbor.IsActive && rNeighbor.DefaultSlot != null)
                    slots[firstSlotIndex]
                        .SetNavigationTarget(rNeighbor.DefaultSlot.PointerHandler, NavigateDirection.Right);
            }

            if (lastSlotIndex != -1 && neighbors.TryGetValue(NavigateDirection.Left, out var lNeighbor))
            {
                if (lNeighbor.IsActive && lNeighbor.DefaultSlot != null)
                    slots[lastSlotIndex].SetNavigationTarget(lNeighbor.DefaultSlot.PointerHandler,
                        NavigateDirection.Left);
            }
        }

        private void UpdateVerticalNeighbor(int i, NavigateDirection dir)
        {
            var slot = slots[i];
            if (!neighbors.TryGetValue(dir, out var neighborList)) return;

            if (!neighborList.IsActive) return;

            var neighbor = neighborList.GetHorizontalSlot(i, dir);
            if (neighbor.IsActive)
            {
                slot.SetNavigationTarget(neighbor.PointerHandler, dir);
            }
        }

        public override CustomNaviSlot GetVerticalSlot(int i, NavigateDirection toDir)
        {
            return toDir == NavigateDirection.Left ? slots.LastOrDefault(x => x.IsActive) : DefaultSlot;
        }

        public override CustomNaviSlot GetHorizontalSlot(int i, NavigateDirection toDir)
        {
            var targetIdx = Mathf.Clamp(i, 0, slots.Count - 1);
            return slots[targetIdx];
        }
    }
}
