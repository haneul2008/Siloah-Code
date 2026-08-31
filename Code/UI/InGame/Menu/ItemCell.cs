using System;
using Code.Core;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu
{
    public abstract class ItemCell<TData> : MonoBehaviour where TData : DisplayableSO
    {
        [SerializeField] private Image icon;
        [SerializeField] private PointerHandler pointerHandler;
        [SerializeField] protected UIViewElement element;
        public PointerHandler PointerHandler => pointerHandler;

        protected TData targetData;
        public TData TargetData => targetData;

        private bool _isInitialized;
        private bool _isNew;
        public Action<TData> OnFocused;
        public Action<TData> OnClick;

        public virtual void SetTargetData(TData newData)
        {
            if (targetData == newData) return;

            
            targetData = newData;
            if (newData)
                icon.sprite = newData.Icon;

            if(PointerHandler.IsFocused) OnFocused?.Invoke(targetData);
            
            Initialize();
        }

        public void Initialize()
        {
            if (_isInitialized) return;
            pointerHandler.Focused += HandleFocused;
            pointerHandler.Pressed += HandlePressed;
            _isInitialized = true;
        }

        private void OnDestroy()
        {
            pointerHandler.Focused -= HandleFocused;
            pointerHandler.Pressed -= HandlePressed;
        }

        private void HandleFocused()
        {
            OnFocused?.Invoke(targetData);
            if (_isNew)
            {
                _isNew = false;
                element.RemoveState(UIStringKeys.NewKey).Forget();
            }
        }

        private void HandlePressed()
        {
            OnClick?.Invoke(targetData);
        }

        public void SetNew(bool isNew = true)
        {
            if (isNew)
                element.AddState(UIStringKeys.NewKey).Forget();
            else
                element.RemoveState(UIStringKeys.NewKey).Forget();
            _isNew = isNew;
        }

        public void SetEquip(bool equip)
        {
            if (equip)
            {
                element.AddState(UIStringKeys.EquipKey).Forget();
            }
            else
            {
                element.RemoveState(UIStringKeys.EquipKey).Forget();
            }
        }
    }
}