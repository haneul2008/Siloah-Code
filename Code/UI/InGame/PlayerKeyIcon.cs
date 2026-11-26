using Code.UI.InputBind;
using Cysharp.Threading.Tasks;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InGame
{
    public class PlayerKeyIcon : KeyIcon
    {
        [SerializeField] private string key;
        [SerializeField] private int idx = -1;
        [SerializeField] private UIInputBindSO keyBind;
        [SerializeField] private bool isPlayer = true;

        private string _realKey;

        private void OnEnable()
        {
            if (keyBind == null)
                return;

            // OnEnable can be called while a device-change event is still being
            // dispatched. Use the bind object's current device explicitly so a
            // newly enabled icon cannot read a stale binding-group cache.
            SetKeyIcon(keyBind.GetCurrentDeviceType());
        }

        protected override void Awake()
        {
            base.Awake();
            keyBind.OnKeyChanged += HandleKeyChange;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            keyBind.OnKeyChanged -= HandleKeyChange;
        }

        private void HandleKeyChange()
        {
            SetKeyIcon();
        }

        protected override void HandleDeviceChange(DeviceType deviceType)
        {
            SetKeyIcon(deviceType);
        }

        public void SetKey(string k)
        {
            key = k;
            SetKeyIcon();
        }

        protected void SetKeyIcon(DeviceType? deviceType = null)
        {
            if (deviceType.HasValue)
            {
                if (isPlayer)
                    _realKey = keyBind.GetPlayerKey(key, deviceType.Value, idx);
                else
                    _realKey = keyBind.GetUIKey(key, deviceType.Value, idx);

                SetIcon(_realKey, deviceType.Value);
                return;
            }

            if (isPlayer)
                _realKey = keyBind.GetPlayerKey(key, idx);
            else
                _realKey = keyBind.GetUIKey(key, idx);
            SetIcon(_realKey);
        }

        public void RefreshIcon(DeviceType deviceType)
        {
            if (keyBind == null)
                return;

            SetKeyIcon(deviceType);
        }
    }
}
