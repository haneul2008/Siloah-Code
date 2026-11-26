using System;
using System.Collections.Generic;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InputBind
{
    internal sealed class UIInputKeyCache
    {
        private readonly Dictionary<string, string> _keyboardInputKeys = new();
        private readonly Dictionary<string, string> _gamepadInputKeys = new();

        public Dictionary<string, string> Current(string currentBindingGroup)
        {
            return string.Equals(currentBindingGroup, UIInputBindingGroups.Gamepad, StringComparison.OrdinalIgnoreCase)
                ? _gamepadInputKeys
                : _keyboardInputKeys;
        }

        public Dictionary<string, string> ForDevice(DeviceType deviceType)
        {
            return ForScheme(deviceType == DeviceType.Keyboard
                ? BindingScheme.KeyboardMouse
                : BindingScheme.Gamepad);
        }

        public Dictionary<string, string> ForScheme(BindingScheme scheme)
        {
            return scheme switch
            {
                BindingScheme.KeyboardMouse => _keyboardInputKeys,
                BindingScheme.Gamepad => _gamepadInputKeys,
                _ => throw new ArgumentOutOfRangeException(nameof(scheme), scheme, null)
            };
        }

        public void Update(string key, string keyboardValue, string gamepadValue)
        {
            _keyboardInputKeys[key] = keyboardValue;
            _gamepadInputKeys[key] = gamepadValue;
        }

        public void Clear()
        {
            _keyboardInputKeys.Clear();
            _gamepadInputKeys.Clear();
        }
    }
}
