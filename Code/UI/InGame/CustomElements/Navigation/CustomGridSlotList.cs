using System;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomGridSlotList : CustomSlotList
    {
        [SerializeField] private GridLayoutGroup grid;

        private int _rowCount;
        private int _colCount;

        protected override void UpdateNavigation()
        {
            _rowCount = grid.Size().y;
            _colCount = grid.Size().x;


            for (int i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (i > 0)
                {
                    var prev = slots[i - 1];
                    prev.SetNavigationTarget(slot.PointerHandler, NavigateDirection.Right);
                    slot.SetNavigationTarget(prev.PointerHandler, NavigateDirection.Left);
                }

                if (i + _colCount < slots.Count)
                {
                    var down  = slots[i + _colCount];
                    down.SetNavigationTarget(slot.PointerHandler, NavigateDirection.Up);
                    slot.SetNavigationTarget(down.PointerHandler, NavigateDirection.Down);
                }
                else if (slots.Count >= _colCount)
                {
                    var down  = slots[^1];
                    slot.SetNavigationTarget(down.PointerHandler, NavigateDirection.Down);
                }
            }
                //TODO: 나중에 만들기 
                // if (neighbors.TryGetValue(NavigateDirection.Right, out var leftNeighbor))
                // if (neighbors.TryGetValue(NavigateDirection.Left, out var leftNeighbor))

            if (neighbors.TryGetValue(NavigateDirection.Up, out var upNeighbors))
            {
                if (upNeighbors.IsActive)
                {
                    for (var i = 0; i < _colCount; i++)
                    {
                        var targetSlot = upNeighbors.GetHorizontalSlot(i, NavigateDirection.Up).PointerHandler;
                        Debug.Log($"Target slot : {targetSlot}");
                        slots[i].SetNavigationTarget(targetSlot, NavigateDirection.Up);
                    }
                }
            }

            if (neighbors.TryGetValue(NavigateDirection.Down, out var downNeighbors))
            {
                if (downNeighbors.IsActive)
                {
                    for (var i = 0; i < slots.Count % _colCount; i++)
                    {
                        slots[i].SetNavigationTarget(
                            downNeighbors.GetHorizontalSlot(i, NavigateDirection.Down).PointerHandler,
                            NavigateDirection.Down);
                    }
                }
            }
        }

        public override CustomNaviSlot GetVerticalSlot(int i, NavigateDirection toDir)
        {
            switch (toDir)
            {
                case NavigateDirection.Left:
                {
                    var targetIdx = Mathf.Min(i * _colCount, _colCount * (_rowCount - 1));
                    return slots[targetIdx];
                }
                case NavigateDirection.Right:
                {
                    var targetIdx = Mathf.Max((i + 1) * _colCount - 1, slots.Count % _rowCount - 1);
                    return slots[targetIdx];
                }
                case NavigateDirection.Up:
                case NavigateDirection.Down:
                default:
                    return DefaultSlot;
            }
        }

        public override CustomNaviSlot GetHorizontalSlot(int i, NavigateDirection toDir)
        {
            switch (toDir)
            {
                case NavigateDirection.Up:
                {
                    var targetIdx = Mathf.Max(i, slots.Count - 1);
                    return slots[targetIdx];
                }
                case NavigateDirection.Down:
                {
                    var changeIdx = slots.Count % _colCount;
                    var targetIdx = 0;

                    if (i < changeIdx)
                        targetIdx = (_rowCount - 1) * _colCount + i;
                    else
                        targetIdx = Mathf.Max(_rowCount - 2, 0) * _colCount + i;

                    return slots[targetIdx];
                }
                case NavigateDirection.Right:
                case NavigateDirection.Left:
                default:
                    return DefaultSlot;
            }
        }
    }
}