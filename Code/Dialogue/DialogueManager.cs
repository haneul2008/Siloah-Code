using System;
using Code.Setting;
using EventSystem;
using GSheetConv.Runtime;
using UnityEngine;

namespace Code.Dialogue
{
    public class DialogueManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private CSVItemSO dialogueSheet;
        [SerializeField] private CharacterDataList characterDataList;
        [SerializeField] private DialogueCallbackHolder dialogueCallbackHolder;

        private LanguageType _playerLanguage;
        private string[] _choices;
        private string _callback;

        private const string SideKey = "side";
        private const string CharacterKey = "characterID";
        private const string MethodBeforeKey = "methodBefore";
        private const string MethodAfterKey = "methodAfter";
        private const string GotoKey = "goto";
        private const int ChoiceIndex = -1;

        private void Awake()
        {
            _playerLanguage = LocalizationService.CurrentLanguage;
            settingChannel.AddListener<LanguageChangeEvent>(HandleLanguageChange);
            dialogueChannel.AddListener<DialogueStartRequestEvent>(HandleDialogueStart);
            dialogueChannel.AddListener<DialogueInputEvent>(HandleDialogueInput);
        }

        private void OnDestroy()
        {
            settingChannel.RemoveListener<LanguageChangeEvent>(HandleLanguageChange);
            dialogueChannel.RemoveListener<DialogueStartRequestEvent>(HandleDialogueStart);
            dialogueChannel.RemoveListener<DialogueInputEvent>(HandleDialogueInput);
        }

        private void HandleLanguageChange(LanguageChangeEvent obj)
        {
            _playerLanguage = obj.Language;
        }

        private void HandleDialogueStart(DialogueStartRequestEvent obj) => ShowDialogue(obj.DialogueID);

        private void HandleDialogueInput(DialogueInputEvent obj)
        {
            if(!string.IsNullOrEmpty(_callback)) dialogueCallbackHolder.InvokeMethod(_callback);
            
            if (_choices == null || _choices.Length == 0)
            {
                _callback = null;
                dialogueChannel.RaiseEvent(DialogueEvents.DialogueEndEvent);
                return;
            }

            ShowDialogue(_choices[obj.ChoiceIndex]);
        }

        private void ShowDialogue(string id)
        {
            var text = GetText(id);
            _choices = GetNextChoices(id, out var texts);
            _callback =  dialogueSheet.GetValue(id, MethodAfterKey).Trim();
            var beforeMethod = dialogueSheet.GetValue(id, MethodBeforeKey).Trim();
            if(!string.IsNullOrEmpty(beforeMethod)) dialogueCallbackHolder.InvokeMethod(beforeMethod);

            if (!GetSide(id, out var side)) return;

            if (side == ChoiceIndex)
            {
                if (_choices == null || _choices.Length == 0)
                    dialogueChannel.RaiseEvent(DialogueEvents.SpeechEndEvent);
                else
                    ShowDialogue(_choices[0]);
                return;
            }

            var characterId = dialogueSheet.GetValue(id, CharacterKey).Trim();
            var character = characterDataList.GetCharacter(characterId, _playerLanguage);

            dialogueChannel.RaiseEvent(DialogueEvents.DialogueShowEvent.Initializer(text, texts, side, character));
        }

        private string GetText(string id)
        {
            var text = LocalizationService.GetSheetValue(dialogueSheet, id, _playerLanguage);
            text = LocalizationService.ReplaceSheetTextSeparators(text);
            return text;
        }

        private string[] GetNextChoices(string id, out string[] texts)
        {
            var nextId = dialogueSheet.GetValue(id, GotoKey).Trim();
            if (string.IsNullOrEmpty(nextId))
            {
                texts = null;
                return null;
            }

            var choices = Array.ConvertAll(nextId.Split('/'), p => p.Trim());
            if (choices.Length >= 2)
            {
                texts = new string[choices.Length];
                for (var i = 0; i < texts.Length; i++)
                    texts[i] = GetText(choices[i]);
                return choices;
            }

            if (!GetSide(choices[0], out var side))
            {
                texts = null;
                return null;
            }

            texts = side == ChoiceIndex ? new string[] { GetText(choices[0]) } : null;
            return choices;
        }

        private bool GetSide(string id, out int side)
        {
            if (!int.TryParse(dialogueSheet.GetValue(id, SideKey), out side))
            {
                Debug.LogError($"[DialogueManager] Cannot parse {id} to int!");
                return false;
            }

            return true;
        }
    }
}
