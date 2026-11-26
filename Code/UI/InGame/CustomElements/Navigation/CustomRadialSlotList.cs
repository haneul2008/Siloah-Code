using System;
using System.Collections.Generic;
using System.Linq;
using Input;
using UnityEngine;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomRadialSlotList : CustomSlotList
    {
        [SerializeField] private int centerIdx = 3;

        private List<Transform> _children = new List<Transform>();
        private List<int> _align = new List<int>();

        private int _focusIdx;

        public IReadOnlyList<int> Align => _align;
        public int CenterIdx => centerIdx;

        public Action OnRealign;

        protected override void Initialize()
        {
            base.Initialize();
            _focusIdx = centerIdx;

            var idx = 0;
            foreach (var slot in slots)
            {
                _children.Add(slot.transform);
                _align.Add(idx++);
                slot.OnFocused += HandleFocus;
            }
        }

        private void HandleFocus(RectTransform obj)
        {
            var trm = obj.transform;

            if (!_children.Contains(trm)) return;

            var idx = _children.IndexOf(trm);
            _focusIdx = idx;

            UpdateHorizontalNeighbor(idx, NavigateDirection.Left);
            UpdateHorizontalNeighbor(idx, NavigateDirection.Right);

            var alignIdx = _align.IndexOf(idx);
            var distanceFromCenter = centerIdx - alignIdx;
            if ((distanceFromCenter < 0))
            {
                for (int i = 0; i < Mathf.Abs(distanceFromCenter); i++)
                {
                    var frontIdx = _align[0];
                    var front = _children[frontIdx];
                    front.SetAsLastSibling();
                    _align.RemoveAt(0);
                    _align.Add(frontIdx);
                }
            }
            else
            {
                for (int i = 0; i < Mathf.Abs(distanceFromCenter); i++)
                {
                    var backIdx = _align[^1];
                    var back = _children[backIdx];
                    back.SetAsFirstSibling();
                    _align.RemoveAt(_align.Count - 1);
                    _align.Insert(0, backIdx);
                }
            }

            OnRealign?.Invoke();
        }

        protected override void UpdateNavigation()
        {
            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                var prevIdx = (i - 1 + slots.Count) % slots.Count;
                var prevSlot = slots[prevIdx];

                if (!slot.IsActive)
                {
                    slot.RemoveAllNavigation();
                    prevSlot.SetNavigationTarget(null, inversedChildren ? NavigateDirection.Up : NavigateDirection.Down);
                    continue;
                }

                UpdateHorizontalNeighbor(i, NavigateDirection.Left);
                UpdateHorizontalNeighbor(i, NavigateDirection.Right);

                if (!prevSlot.IsActive)
                {
                    slot.SetNavigationTarget(null, inversedChildren ? NavigateDirection.Down : NavigateDirection.Up);
                    continue;
                }

                prevSlot.SetNavigationTarget(slot.Selectable,
                    inversedChildren ? NavigateDirection.Up : NavigateDirection.Down);
                slot.SetNavigationTarget(prevSlot.Selectable,
                    inversedChildren ? NavigateDirection.Down : NavigateDirection.Up);
            }

            //이건 뭐 어쩌지 -_-;;
            // if (neighbors.TryGetValue(NavigateDirection.Up, out var upNeighbor))
            // {
            //     if (upNeighbor.IsActive && upNeighbor.DefaultSlot != null)
            //     {
            //         foreach (var slot in slots)
            //             slot.SetNavigationTarget(upNeighbor.DefaultSlot.PointerHandler, NavigateDirection.Up);
            //     }
            // }
            //
            // if (neighbors.TryGetValue(NavigateDirection.Down, out var downNeighbor))
            // {
            //     if (downNeighbor.IsActive && downNeighbor.DefaultSlot != null)
            //     {
            //         foreach (var slot in slots)
            //             slot.SetNavigationTarget(downNeighbor.DefaultSlot.PointerHandler, NavigateDirection.Down);
            //     }
            // }
        }

        private void UpdateHorizontalNeighbor(int i, NavigateDirection dir)
        {
            var slot = slots[i];
            if (!neighbors.TryGetValue(dir, out var neighborList))
            {
                slot.SetNavigationTarget(null, dir);
                return;
            }

            if (!neighborList.IsActive)
            {
                slot.SetNavigationTarget(null, dir);
                return;
            }

            var neighbor = neighborList.GetVerticalSlot(i, dir);
            if (neighbor.IsActive)
            {
                slot.SetNavigationTarget(neighbor.Selectable, dir);
            }
            else
            {
                slot.SetNavigationTarget(null, dir);
            }
        }

        public override CustomNaviSlot GetVerticalSlot(int i, NavigateDirection toDir)
        {
            var result = slots[_focusIdx];
            if (!result.IsActive)
                result = slots.FirstOrDefault(x => x.IsActive);
            return result;
        }

        public override CustomNaviSlot GetHorizontalSlot(int i, NavigateDirection toDir)
        {
            var result = slots[_focusIdx];
            if (!result.IsActive)
                result = slots.FirstOrDefault(x => x.IsActive);
            return result;
        }
        
        public bool CanNavigate(NavigateDirection direction)
        {
            var slotIndex = Align[CenterIdx];
            var centerSlot = Slots[slotIndex];
            return centerSlot.GetNavigation(direction) != null;
        }
    }
}