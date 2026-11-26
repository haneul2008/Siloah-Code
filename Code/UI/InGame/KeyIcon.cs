using System;
using Code.UI.InputBind;
using UnityEngine;
using UnityEngine.UI;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InGame
{
    public class KeyIcon : MonoBehaviour
    {
        [SerializeField] protected KeyIconDataSO iconData;
        [SerializeField] private Image icon;
        protected string _key;
        protected DeviceType _deviceType;
        private bool _useCurrentGamepadIcon;
        private bool _useBoundInputIcon;
        private UIInputBindSO _boundInputBind;
        private string _boundActionName;
        private int _boundBindingIndex = -1;
        private bool _boundIsPlayer;

        protected virtual void Awake()
        {
            iconData.OnDeviceChange += HandleDeviceChange;
        }

        protected virtual void OnDestroy()
        {
            iconData.OnDeviceChange -= HandleDeviceChange;
        }

        protected virtual void HandleDeviceChange(DeviceType deviceType)
        {
            if (_useBoundInputIcon)
            {
                SetBoundInputIcon(deviceType);
                return;
            }

            // A device-change event can arrive before this icon receives its key.
            // In that case there is nothing to refresh yet.
            if (string.IsNullOrWhiteSpace(_key))
                return;

            if (_useCurrentGamepadIcon)
                SetGamepadIcon(_key);
            else
                SetIcon(_key, deviceType);
        }

        public void SetUIKey(UIInputBindSO bind, string actionName, int index = -1)
        {
            SetBoundInput(bind, actionName, false, index);
        }

        public void SetPlayerKey(UIInputBindSO bind, string actionName, int index = -1)
        {
            SetBoundInput(bind, actionName, true, index);
        }

        private void SetBoundInput(UIInputBindSO bind, string actionName, bool isPlayer, int index)
        {
            _useBoundInputIcon = bind != null && !string.IsNullOrWhiteSpace(actionName);
            _boundInputBind = bind;
            _boundActionName = actionName;
            _boundIsPlayer = isPlayer;
            _boundBindingIndex = index;

            if (_useBoundInputIcon)
            {
                SetBoundInputIcon(_boundInputBind.GetCurrentDeviceType());
            }
        }

        private void SetBoundInputIcon(DeviceType deviceType)
        {
            if (_boundInputBind == null)
                return;

            string key = _boundIsPlayer
                ? _boundInputBind.GetPlayerKey(_boundActionName, deviceType, _boundBindingIndex)
                : _boundInputBind.GetUIKey(_boundActionName, deviceType, _boundBindingIndex);

            SetIconFromDevice(key, deviceType);
        }

        public virtual void SetIcon(string key, DeviceType deviceType = DeviceType.None)
        {
            if (string.IsNullOrWhiteSpace(key))
                return;

            _useBoundInputIcon = false;
            _useCurrentGamepadIcon = false;
            _key = key.ToLower();
            _deviceType = deviceType; 

            Sprite result = deviceType == DeviceType.None
                ? iconData.GetIcon(key)
                : iconData.GetIcon(key, deviceType);

            ApplyIcon(result);

// #if UNITY_EDITOR || DEVELOPMENT_BUILD
//             Debug.Log(
//                 $"[KeyIcon] object={name}, key='{key}', requestedDevice={deviceType}, " +
//                 $"icon={(icon ? icon.name : "NULL")}, sprite={(result ? result.name : "NULL")}"
//             );
// #endif

        }

        private void SetIconFromDevice(string key, DeviceType deviceType)
        {
            _useCurrentGamepadIcon = false;
            _key = string.IsNullOrWhiteSpace(key) ? string.Empty : key.ToLower();
            _deviceType = deviceType;

            Sprite result = iconData.GetIcon(_key, deviceType);
            ApplyIcon(result);

// #if UNITY_EDITOR || DEVELOPMENT_BUILD
//             Debug.Log(
//                 $"[KeyIcon] bound object={name}, action='{_boundActionName}', key='{_key}', " +
//                 $"requestedDevice={deviceType}, sprite={(result ? result.name : "NULL")}"
//             );
// #endif
        }

        private void ApplyIcon(Sprite sprite)
        {
            if (icon != null)
                icon.sprite = sprite;
        }

        public void SetGamepadIcon(string key)
        {
            _useBoundInputIcon = false;
            _useCurrentGamepadIcon = true;
            _key = key.ToLower();
            _deviceType = iconData.GetCurrentGamepadType();
            Sprite result = iconData.GetIcon(key, _deviceType);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log(
                $"[KeyIcon] object={name}, key='{key}', requestedDevice={_deviceType}, " +
                $"icon={(icon ? icon.name : "NULL")}, sprite={(result ? result.name : "NULL")}"
            );
#endif

            ApplyIcon(result);
        }
    }
}
