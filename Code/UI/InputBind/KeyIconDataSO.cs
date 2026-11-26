using System;
using System.Collections.Generic;
using EventSystem;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InputBind
{
    [CreateAssetMenu(fileName = "KeyIconData", menuName = "SO/UI/KeyIconData", order = 0)]
    public class KeyIconDataSO : ScriptableObject
    {
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private List<IconData> keyboardIcons = new();
        [SerializeField] private List<IconData> xboxIcons = new();
        [SerializeField] private List<IconData> psIcons = new();

        private DeviceType _deviceType;
        private bool _isInitialized;

        public Dictionary<string, Sprite> KeyboardIcons;
        public Dictionary<string, Sprite> XboxIcons;
        public Dictionary<string, Sprite> PSIcons;
        
        public Action<DeviceType> OnDeviceChange;

        public DeviceType GetCurrentGamepadType()
        {
            return _deviceType == DeviceType.PS ? DeviceType.PS : DeviceType.Xbox;
        }

        public void Initialize()
        {
            EnsureIconDictionaries();

            if (_isInitialized)
                return;

            settingChannel?.AddListener<DeviceChangeEvent>(HandleDeviceChange);
            _isInitialized = true;
        }

        public void Dispose()
        {
            if (!_isInitialized)
                return;

            settingChannel?.RemoveListener<DeviceChangeEvent>(HandleDeviceChange);
            _isInitialized = false;
        }

        private void HandleDeviceChange(DeviceChangeEvent obj)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log($"[KeyIconData] DeviceChange -> {obj.DeviceType}");
#endif

            _deviceType = obj.DeviceType;
            OnDeviceChange?.Invoke(_deviceType);
        }

        public Sprite GetIcon(string k)
        {
            return GetIcon(k, _deviceType);
        }

        public Sprite GetIcon(string k, DeviceType deviceType)
        {
            if (string.IsNullOrWhiteSpace(k))
                return null;

            EnsureIconDictionaries();

            if (deviceType == DeviceType.None)
                deviceType = _deviceType;

            k = k.ToLower();
            var icons = deviceType switch
            {
                DeviceType.Keyboard => KeyboardIcons,
                DeviceType.Xbox => XboxIcons,
                DeviceType.PS => PSIcons,
                _ => null
            };

            Sprite result = icons?.GetValueOrDefault(k);
//
// #if UNITY_EDITOR || DEVELOPMENT_BUILD
//             Debug.Log(
//                 $"[KeyIconData] key='{k}', requestedDevice={deviceType}, currentDevice={_deviceType}, " +
//                 $"sprite={(result ? result.name : "NULL")}"
//             );
// #endif

            return result;
        }

        private void EnsureIconDictionaries()
        {
            KeyboardIcons ??= CreateIconDictionary(keyboardIcons);
            XboxIcons ??= CreateIconDictionary(xboxIcons);
            PSIcons ??= CreateIconDictionary(psIcons);
        }

        private static Dictionary<string, Sprite> CreateIconDictionary(List<IconData> iconData)
        {
            var icons = new Dictionary<string, Sprite>();

            if (iconData == null)
                return icons;

            foreach (var data in iconData)
            {
                if (data == null || string.IsNullOrWhiteSpace(data.keyName))
                    continue;

                icons[data.keyName.ToLower()] = data.sprite;
            }

            return icons;
        }
    }

    [Serializable]
    public class IconData
    {
        public string keyName;
        public Sprite sprite;
    }
}
