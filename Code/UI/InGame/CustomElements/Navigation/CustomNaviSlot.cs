using System;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements.Navigation
{
    public class CustomNaviSlot : MonoBehaviour
    {
        [SerializeField] private PointerHandler pointHandler;

        private IFocusable _focusable;
        private IActivable _activable;
        private Selectable _selectable;

        public Selectable Selectable => _selectable != null
            ? _selectable
            : _selectable = pointHandler != null ? pointHandler : GetComponent<Selectable>();

        public bool IsActive => Selectable != null && Selectable.IsInteractable();

        private RectTransform _rectTransform;

        public Action<RectTransform> OnFocused;
        public Action<bool> OnActivated;

        private void Awake()
        {
            if (pointHandler != null)
            {
                _selectable = pointHandler;
                _focusable = pointHandler;
                _activable = pointHandler;
            }
            else
            {
                _selectable = GetComponent<Selectable>();
                if (Selectable == null)
                {
                    Debug.LogError($"[{name}] Selectable component을 찾을 수 없습니다.", this);
                    return;
                }

                if (Selectable is not IFocusable focusable)
                {
                    Debug.LogWarning($"[{name}] {Selectable.name} is not Focusable", this);
                    return;
                }

                if (Selectable is not IActivable activable)
                {
                    Debug.LogWarning($"[{name}] {Selectable.name} is not Activable", this);
                    return;
                }
                
                _focusable = focusable;
                _activable = activable;
            }

            _rectTransform = GetComponent<RectTransform>();


            _activable.Activated += HandleActivated;
            _focusable.Focused += HandleFocused;
        }

        private void OnDestroy()
        {
            if (_activable != null)
                _activable.Activated -= HandleActivated;

            if (_focusable != null)
                _focusable.Focused -= HandleFocused;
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
            var navigation = Selectable.navigation;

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

            Selectable.navigation = navigation;
        }

        public UnityEngine.UI.Navigation GetNavigation()
        {
            if (Selectable == null)
            {
                Debug.LogError($"[{name}] Selectable이 초기화되지 않았습니다.", this);
                return default;
            }

            return Selectable.navigation;
        }

        public Selectable GetNavigation(NavigateDirection direction)
        {
            if (Selectable == null) return null;

            return direction switch
            {
                NavigateDirection.Up => Selectable.navigation.selectOnUp,
                NavigateDirection.Down => Selectable.navigation.selectOnDown,
                NavigateDirection.Left => Selectable.navigation.selectOnLeft,
                NavigateDirection.Right => Selectable.navigation.selectOnRight,
                _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
            };
        }

        public void RemoveAllNavigation()
        {
            if (Selectable == null)
                return;

            var navigation = Selectable.navigation;
            navigation.selectOnUp = null;
            navigation.selectOnDown = null;
            navigation.selectOnLeft = null;
            navigation.selectOnRight = null;
            Selectable.navigation = navigation;
        }
    }
}
