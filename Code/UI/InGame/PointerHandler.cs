using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.UI.InGame
{
    [RequireComponent(typeof(UIViewElement))]
    public class PointerHandler : Selectable, ISubmitHandler, IActivable, IFocusable
    {
        [field: SerializeField] public bool CanBePressed { get; private set; } = true;
        private UIViewElement _viewElement;
        private bool _isFocused;
        private bool _isPressed;
        private bool _isInactive;
        private bool _movementInputBlocked;

        public bool IsFocused => _isFocused;

        public Action Pressed;
        public Action Defocused;
        public Action Focused { get; set; }
        public Action<bool> Activated { get; set; }

        protected override void Awake()
        {
            base.Awake();
            _viewElement = GetComponent<UIViewElement>();
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            switch (state)
            {
                case SelectionState.Normal:
                    SetFocus(false);
                    SetInteractable(true);
                    SetPressed(false).Forget();
                    break;
                case SelectionState.Highlighted:
                    Select();
                    break;
                case SelectionState.Pressed:
                    if (CanBePressed)
                        SetPressed(true).Forget();
                    break;
                case SelectionState.Selected:
                    SetFocus(true);
                    SetPressed(false).Forget();
                    break;
                case SelectionState.Disabled:
                    SetFocus(false);
                    SetInteractable(false);
                    // SetPressed(false).Forget();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }

        // public virtual void OnPointerEnter(PointerEventData eventData) => SetFocus(true);
        // public virtual void OnPointerExit(PointerEventData eventData) => target.RemoveState("hover").Forget();

        private void SetFocus(bool focus, bool withEvent = true)
        {
            if (_viewElement == null) return;
            if (_isFocused == focus) return;
            _isFocused = focus;

            if (focus)
            {
                _viewElement.AddState(UIStringKeys.FocusKey, 5).Forget();
                _viewElement.PlayEffect(UIStringKeys.FocusKey).Forget();
                if (withEvent)
                    Focused?.Invoke();
            }
            else
            {
                _viewElement.RemoveState(UIStringKeys.FocusKey).Forget();
                _viewElement.PlayEffect(UIStringKeys.DefocusKey).Forget();
                if (withEvent)
                    Defocused?.Invoke();
            }
        }

        public void SetInteractable(bool isInteractable)
        {
            if (_viewElement == null) return;
            var shouldBeInactive = !isInteractable;
            if (_isInactive == shouldBeInactive) return;
            _isInactive = shouldBeInactive;

            Activated?.Invoke(isInteractable);
            if (isInteractable)
            {
                _viewElement.RemoveState(UIStringKeys.InactiveKey, true).Forget();
                _viewElement.PlayEffect(UIStringKeys.ActiveKey).Forget();
            }
            else
            {
                _viewElement.AddState(UIStringKeys.InactiveKey, 2, true).Forget();
                _viewElement.PlayEffect(UIStringKeys.InactiveKey).Forget();
            }
        }

        private async UniTask SetPressed(bool isPressed, bool withEvent = true)
        {
            if (_viewElement == null) return;
            if (_isPressed == isPressed) return;
            _isPressed = isPressed;

            if (isPressed)
            {
                if (withEvent)
                    Pressed?.Invoke();
                _viewElement.PlayEffect(UIStringKeys.PressKey).Forget();
                await _viewElement.AddState(UIStringKeys.PressKey, 7);
            }
            else
            {
                _viewElement.PlayEffect(UIStringKeys.ReleaseKey).Forget();
                await _viewElement.RemoveState(UIStringKeys.PressKey);
            }
        }

        public async void OnSubmit(BaseEventData eventData)
        {
            if (!CanBePressed) return;
            await SetPressed(true);
            await SetPressed(false);
        }

        public override void OnMove(AxisEventData eventData)
        {
            if (_movementInputBlocked)
            {
                eventData.Use();
                return;
            }

            base.OnMove(eventData);
        }

        public void SetMovementInputBlocked(bool blocked)
        {
            _movementInputBlocked = blocked;
        }

        public void SetCanBePressed(bool canBePressed)
        {
            CanBePressed = canBePressed;
            if (canBePressed)
            {
                _viewElement.RemoveState(UIStringKeys.DisablePressKey).Forget();
                _viewElement.PlayEffect(UIStringKeys.EnablePressKey).Forget();
            }
            else
            {
                _viewElement.AddState(UIStringKeys.DisablePressKey).Forget();
                _viewElement.PlayEffect(UIStringKeys.DisablePressKey).Forget();
            }
        }

    }
}
