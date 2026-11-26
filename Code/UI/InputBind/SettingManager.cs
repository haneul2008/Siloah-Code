using Code.Setting;
using Code.UI.InGame.Setting;
using Cysharp.Threading.Tasks;
using GSheetConv.Runtime;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InputBind
{
    [DefaultExecutionOrder(-1)]
    public class SettingManager : MonoBehaviour
    {
        [SerializeField] private UIInputBindSO  uiInputBindSO;
        [SerializeField] private UserSettingSO userSettingSo;
        [SerializeField] private CSVItemSO itemDescSheet;
        [SerializeField] private KeyIconDataSO keyIconDataSO;

        private DeviceChangeDetector _deviceChangeDetector;

        private async void Awake()
        {
            LocalizationService.SetUserSettingSO(userSettingSo);
            LocalizationService.SetItemDescSheet(itemDescSheet);
            uiInputBindSO.Initialize();
            keyIconDataSO.Initialize();
            await userSettingSo.InitializeAsync();

            _deviceChangeDetector = new DeviceChangeDetector();
            _deviceChangeDetector.OnDeviceChanged += HandleDeviceChanged;
            _deviceChangeDetector.Initialize();
        }

        private void OnDestroy()
        {
            if (_deviceChangeDetector != null)
            {
                _deviceChangeDetector.OnDeviceChanged -= HandleDeviceChanged;
                _deviceChangeDetector.Dispose();
                _deviceChangeDetector = null;
            }

            LocalizationService.SetUserSettingSO(null);
            LocalizationService.SetItemDescSheet(null);
            userSettingSo.Dispose();
            uiInputBindSO.Dispose();
            keyIconDataSO.Dispose();
        }

        private void HandleDeviceChanged(DeviceType deviceType)
        {
            if (userSettingSo.userData.deviceType == deviceType)
                return;

            userSettingSo.SetDeviceType(deviceType);
        }
    }
}
