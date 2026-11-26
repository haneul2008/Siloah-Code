using System;
using System.Collections;
using Code.UI.InGame;
using Code.UI.InGame.Setting;
using EventSystem;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.Tutorials
{
    [DefaultExecutionOrder(-2)]
    public class TutorialKeyInfo : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private GameObject keyboardObject;
        [SerializeField] private GameObject gamepadObject;

        private void Awake()
        {
            settingChannel.AddListener<DeviceChangeEvent>(HandleDeviceChange);

            if (DeviceChangeDetector.TryGetInitialDeviceType(out var deviceType))
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.Log($"[TutorialKeyInfo] initial device={deviceType}");
#endif

                ApplyDeviceType(deviceType);
            }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            else
            {
                Debug.Log("[TutorialKeyInfo] initial device=NONE");
            }
#endif
        }

        private void OnDestroy()
        {
            if (_pendingApply != null)
                StopCoroutine(_pendingApply);

            settingChannel.RemoveListener<DeviceChangeEvent>(HandleDeviceChange);
        }

        private void HandleDeviceChange(DeviceChangeEvent obj)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log($"[TutorialKeyInfo] DeviceChange -> {obj.DeviceType}");
#endif

            // Other listeners update UIInputBindSO and KeyIconDataSO from the
            // same event. Wait until those listeners have finished before
            // activating the keyboard/gamepad hierarchy; activating it now
            // invokes PlayerKeyIcon.OnEnable with stale binding state.
            if (_pendingApply != null)
                StopCoroutine(_pendingApply);

            _pendingApply = StartCoroutine(ApplyDeviceTypeNextFrame(obj.DeviceType));
        }

        private Coroutine _pendingApply;

        private IEnumerator ApplyDeviceTypeNextFrame(DeviceType deviceType)
        {
            yield return null;
            _pendingApply = null;
            ApplyDeviceType(deviceType);
        }

        private void ApplyDeviceType(DeviceType deviceType)
        {
            bool isKeyboard = deviceType == DeviceType.Keyboard;
            keyboardObject.SetActive(isKeyboard);
            gamepadObject.SetActive(!isKeyboard);

            RefreshIcons(keyboardObject, deviceType);
            RefreshIcons(gamepadObject, deviceType);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.Log(
                $"[TutorialKeyInfo] activeDevice={deviceType}, " +
                $"keyboardActive={keyboardObject.activeSelf}, gamepadActive={gamepadObject.activeSelf}"
            );
#endif
        }

        private static void RefreshIcons(GameObject root, DeviceType deviceType)
        {
            if (root == null)
                return;

            foreach (var icon in root.GetComponentsInChildren<PlayerKeyIcon>(true))
            {
                icon.RefreshIcon(deviceType);
            }
        }
    }
}
