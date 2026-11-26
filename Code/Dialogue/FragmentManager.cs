using System;
using Code.Setting;
using EventSystem;
using GSheetConv.Runtime;
using UnityEngine;

namespace Code.Dialogue
{
    public class FragmentManager : MonoBehaviour
    {

        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private CSVItemSO fragmentSheet;

        private LanguageType _playerLanguage;
        private string[] _choices;
        private string _callback;

        private const string TitleKey = "_title";
        private const string BodyKey = "_body";

        private void Awake()
        {
            _playerLanguage = LocalizationService.CurrentLanguage;
            settingChannel.AddListener<LanguageChangeEvent>(HandleLanguageChange);
            dialogueChannel.AddListener<FragmentShowRequestEvent>(HandleFragmentStart);
        }

        private void OnDestroy()
        {
            settingChannel.RemoveListener<LanguageChangeEvent>(HandleLanguageChange);
            dialogueChannel.RemoveListener<FragmentShowRequestEvent>(HandleFragmentStart);
        }

        private void HandleLanguageChange(LanguageChangeEvent obj)
        {
            _playerLanguage = obj.Language;
        }

        private void HandleFragmentStart(FragmentShowRequestEvent obj) => ShowDialogue(obj.FragmentID);

        private void ShowDialogue(string id)
        {
            var titleKey = id + TitleKey;
            var bodyKey = id + BodyKey;
            var title = GetText(titleKey);
            var body = GetText(bodyKey);

            dialogueChannel.RaiseEvent(DialogueEvents.FragmentShowEvent.Initializer(title, body));
        }

        private string GetText(string id)
        {
            var text = LocalizationService.GetSheetValue(fragmentSheet, id, _playerLanguage);
            text = LocalizationService.ReplaceSheetTextSeparators(text);
            return text;
        }
    }
}
