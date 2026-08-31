using System;
using EventSystem;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.Tutorials
{
    public class TutorialKeyInfo : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private GameObject keyboardObject;
        [SerializeField] private GameObject gamepadObject;

        private void Awake()
        {
            settingChannel.AddListener<DeviceChangeEvent>(HandleDeviceChange);
        }

        private void OnDestroy()
        {
            settingChannel.RemoveListener<DeviceChangeEvent>(HandleDeviceChange);
        }

        private void HandleDeviceChange(DeviceChangeEvent obj)
        {
            keyboardObject.SetActive(obj.DeviceType == DeviceType.Keyboard);
            gamepadObject.SetActive(obj.DeviceType != DeviceType.Keyboard);
        }
    }
}