using System;
using System.Collections.Generic;
using System.Linq;
using Code.UI.InputBind;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InGame.Setting
{
    [Serializable]
    public struct RebindButton
    {
        public PointerHandler Pointer;
        public DeviceType DeviceType;
    }

    public class KeyRebindPart : MonoBehaviour
    {
        [SerializeField] private RebindButton[] rebindButtons;
        [SerializeField] private UIInputBindSO bindSo;
        private Dictionary<PointerHandler, DeviceType> _rebindButtons;
        private PointerHandler _activeButton;
        private PointerHandler _inactiveButton;
        
        public Action<DeviceType> OnRebind;
        private void Awake()
        {
            _rebindButtons = rebindButtons.ToDictionary(k => k.Pointer, v => v.DeviceType);
            foreach (var rb in _rebindButtons)
            {
                rb.Key.Pressed += ()=> OnRebind?.Invoke(rb.Value);
            }

            if (bindSo != null)
                bindSo.OnKeyChanged += RefreshButtonInteractability;
        }

        private void Start()
        {
            // Child PointerHandlers/UIViewElements must finish Awake before applying the initial visual state.
            RefreshButtonInteractability();
        }

        private void OnDestroy()
        {
            foreach (var rb in _rebindButtons)
            {
                rb.Key.Pressed = null;
            }

            if (bindSo != null)
                bindSo.OnKeyChanged -= RefreshButtonInteractability;
        }

        public void Focus()
        {
            foreach (var rebindButton in rebindButtons)
            {
                if (rebindButton.Pointer != null && rebindButton.Pointer.interactable)
                {
                    rebindButton.Pointer.Select();
                    return;
                }
            }
        }

        private void RefreshButtonInteractability()
        {
            bool wasActiveButtonFocused = _activeButton != null && _activeButton.IsFocused;
            PointerHandler nextActiveButton = null;
            PointerHandler nextInactiveButton = null;
            foreach (var rebindButton in _rebindButtons)
            {
                bool isActive = bindSo != null && bindSo.IsDeviceActive(rebindButton.Value);
                rebindButton.Key.interactable = isActive;
                rebindButton.Key.SetInteractable(isActive);

                if (isActive)
                    nextActiveButton = rebindButton.Key;
                else
                    nextInactiveButton = rebindButton.Key;
            }

            if (wasActiveButtonFocused && _activeButton != nextActiveButton)
                nextActiveButton?.Select();

            _activeButton = nextActiveButton;
            _inactiveButton = nextInactiveButton;
        }
    }
}
