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

        protected virtual void Awake()
        {
            iconData.OnDeviceChange += HandleDeviceChange;
        }

        protected virtual void OnDestroy()
        {
            iconData.OnDeviceChange -= HandleDeviceChange;
        }

        private void HandleDeviceChange()
        {
            SetIcon(_key,_deviceType);
        }

        public virtual void SetIcon(string key, DeviceType deviceType = DeviceType.None)
        {
            _key = key.ToLower();
            _deviceType = deviceType; 
            if (deviceType == DeviceType.None)
                icon.sprite = iconData.GetIcon(key);
            else
                icon.sprite = iconData.GetIcon(key, deviceType);
        }
    }
}