using System;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomNaviSlot : MonoBehaviour
    {
        [SerializeField] private PointerHandler pointerHandler;

        public PointerHandler PointerHandler => pointerHandler;
        public bool IsActive => pointerHandler.IsInteractable();

        private RectTransform _rectTransform;
        
        public Action<RectTransform> OnFocused;
        public Action<bool> OnActivated;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            pointerHandler.Activated += HandleActivated;
            pointerHandler.Focused += HandleFocused;
        }

        private void OnDestroy()
        {
            pointerHandler.Activated -= HandleActivated;
            pointerHandler.Focused -= HandleFocused;
        }

        private void HandleFocused()
        {
            OnFocused?.Invoke(_rectTransform);
        }

        private void HandleActivated(bool obj)
        {
            OnActivated?.Invoke(obj);
        }

        public void SetNavigationTarget(Selectable target, NavigateDirection direction)
        {
            var navigation = pointerHandler.navigation;

            switch (direction)
            {
                case NavigateDirection.Up:
                    navigation.selectOnUp = target;
                    break;
                case NavigateDirection.Down:
                    navigation.selectOnDown = target;
                    break;
                case NavigateDirection.Left:
                    navigation.selectOnLeft = target;
                    break;
                case NavigateDirection.Right:
                    navigation.selectOnRight = target;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
            }

            pointerHandler.navigation = navigation;
        }

        public UnityEngine.UI.Navigation GetNavigation()
        {
            return pointerHandler.navigation;
        }

        public void RemoveAllNavigation()
        {
            var navigation = pointerHandler.navigation;
            navigation.selectOnUp = null;
            navigation.selectOnDown = null;
            navigation.selectOnLeft = null;
            navigation.selectOnRight = null;
            pointerHandler.navigation = navigation;
        }
    }
}
