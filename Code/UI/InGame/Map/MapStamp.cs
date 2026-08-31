using System;
using Code.Stages;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Code.UI.InGame.Map
{
    public class MapStamp : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private StageDataSO targetData;
        [SerializeField] private PointerHandler pointerHandler;

        public PointerHandler PointerHandler => pointerHandler;
        public StageDataSO TargetData => targetData;

        public Action<MapStamp> OnFocus;
        public Action<StageDataSO> OnPress;

        private void Awake()
        {
            pointerHandler.Pressed += HandlePressed;
            pointerHandler.Focused += HandleFocused;
            RefreshTitle();
        }

        private void OnEnable()
        {
            LocalizationSettings.SelectedLocaleChanged += HandleLocaleChanged;
            RefreshTitle();
        }

        private void OnDisable()
        {
            LocalizationSettings.SelectedLocaleChanged -= HandleLocaleChanged;
        }

        private void HandleLocaleChanged(Locale _)
        {
            RefreshTitle();
        }

        private void HandlePressed() => OnPress?.Invoke(targetData);

        private void HandleFocused()
        {
            Debug.Log($"Target data {TargetData} selected");
            OnFocus?.Invoke(this);
        }

        public void SetInteractable(bool value)
        {
            pointerHandler.interactable = value;
        }

        private void RefreshTitle()
        {
            title.text = targetData != null ? targetData.DisplayName : string.Empty;
        }
    }
}
