using System;
using Code.Setting;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using GSheetConv.Runtime;
using TMPro;
using UnityEngine;
using Random = System.Random;

namespace Code.UI.InGame.Fade
{
    public class LoadingText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private UIViewElement element;
        [SerializeField] private CSVItemSO loadingTooltipSheet;
        [SerializeField] private float delay = 5f;
        private LanguageType _playerLanguage;
        private readonly Random _randomObj = new Random();

        private bool _isShowing;

        private void Awake()
        {
            _playerLanguage = LocalizationService.CurrentLanguage;
            settingChannel.AddListener<LanguageChangeEvent>(HandleLanguageChange);
        }

        private void OnDestroy()
        {
            settingChannel.RemoveListener<LanguageChangeEvent>(HandleLanguageChange);
        }

        private void HandleLanguageChange(LanguageChangeEvent obj)
        {
            _playerLanguage = obj.Language;
        }

        public void Show()
        {
            _isShowing = true;
            ShowText();
        }

        public void Hide()
        {
            _isShowing = false;
        }

        private async void ShowText(int prev = -1)
        {
            if (!_isShowing) return;
            int randIdx = -1;
            do
            {
                randIdx = _randomObj.Next(0, loadingTooltipSheet.keys.Count);
            } while (randIdx == prev);

            var randKey = loadingTooltipSheet.keys[randIdx];
            var newText = GetText(randKey);
            
            text.text = newText;
            await element.RemoveState(UIStringKeys.HideTextKey);
            await UniTask.WaitForSeconds(delay);
            await element.AddState(UIStringKeys.HideTextKey);
            ShowText(randIdx);
        }

        private string GetText(string id)
        {
            var txt = LocalizationService.GetSheetValue(loadingTooltipSheet, id, _playerLanguage);
            txt = LocalizationService.ReplaceSheetTextSeparators(txt);
            return txt;
        }
    }
}
