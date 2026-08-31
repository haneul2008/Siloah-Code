using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements.Navigation
{
    [RequireComponent(typeof(ScrollRect))]
    public class CustomAutoScroller : MonoBehaviour
    {
        [SerializeField] private CustomSlotList slots;
        private ScrollRect _scrollRect;

        private List<CustomNaviSlot> _subSlots = new List<CustomNaviSlot>();

        private void Awake()
        {
            _scrollRect = GetComponent<ScrollRect>();
            slots.OnUpdate += HandleUpdate;
        }

        private void OnDestroy()
        {
            slots.OnUpdate -= HandleUpdate;

            foreach (var slot in _subSlots)
            {
                slot.OnFocused -= AutoFollow;
            }
        }

        private void HandleUpdate()
        {
            foreach (var slot in slots.Slots)
            {
                if (_subSlots.Contains(slot)) continue;
                _subSlots.Add(slot);
                slot.OnFocused += AutoFollow;
            }
        }

        private void AutoFollow(RectTransform obj)
        {
            var targetPos = _scrollRect.GetSnapToPositionToBringChildIntoView(obj);
            var vector3 = _scrollRect.content.localPosition;

            if (_scrollRect.horizontal)
                vector3.x = targetPos.x;
            if(_scrollRect.vertical)
                vector3.y = targetPos.y;

            _scrollRect.content.localPosition = vector3;
        }
    }
}