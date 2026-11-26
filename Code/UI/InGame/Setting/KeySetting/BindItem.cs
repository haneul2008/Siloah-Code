using System;
using Code.UI.InputBind;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using Input;
using TMPro;
using UnityEngine;
using DeviceType = Code.Setting.DeviceType;

namespace Code.UI.InGame.Setting.KeySetting
{
    public abstract class BindItem : KeyIcon
    {
        [SerializeField] private UIViewElement listeningElement;
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private PointerHandler pointerHandler;
        
        public PointerHandler PointerHandler => pointerHandler;

        public Action<BindItem> OnBindItemClick;
        public Action<bool> OnBinding;
        
        protected UIInputBindSO BindSO { get; private set; }
        protected DeviceType DeviceType { get; private set; }
        private new void Awake()
        {
            pointerHandler.Pressed += HandlePressed;
        }

        public virtual void Initialize(UIInputBindSO bind, DeviceType device)
        {
            if (BindSO != null)
            {
                BindSO.OnKeyChanged -= HandleKeyChanged;
            }

            BindSO = bind;
            DeviceType = device;

            if (BindSO != null)
            {
                BindSO.OnKeyChanged += HandleKeyChanged;
            }

            Refresh();
        }

        private new void OnDestroy()
        {
            pointerHandler.Pressed -= HandlePressed;
            if (BindSO != null)
            {
                BindSO.OnKeyChanged -= HandleKeyChanged;
            }
        }

        private void HandlePressed()
        {
            if (BindSO == null || !BindSO.IsDeviceActive(DeviceType))
                return;

            OnBindItemClick?.Invoke(this);
            listeningElement.AddState(UIStringKeys.ListeningKey, 10).Forget();
            
            OnBinding?.Invoke(true);
            TriggerRebind();
        }

        private void HandleKeyChanged()
        {
            listeningElement.RemoveState(UIStringKeys.ListeningKey).Forget();
            OnBinding?.Invoke(false);
            Refresh();
        }

        protected override void HandleDeviceChange(DeviceType deviceType)
        {
            // A BindItem belongs to one fixed rebinding control. The global
            // device event still updates the rest of the UI, but must not
            // overwrite this item's icon with the last-used device type.
            Refresh();
        }

        protected abstract void Refresh();
        protected abstract void TriggerRebind();
    }
}
