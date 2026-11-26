using System;
using Code.Setting;
using EventSystem;
using GSheetConv.Runtime;
using UnityEngine;

namespace Code.Dialogue
{
    public class SpeechManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private GameEventChannelSO settingChannel;
        [SerializeField] private CSVItemSO speechSheet;
        [SerializeField] private CharacterDataList characterDataList;

        private bool _doesStop;
        private SpeechPositionData[] _positions;
        private LanguageType _playerLanguage;

        private string[] _choices;

        private const string GotoKey = "goto";
        private const string CharacterKey = "character";
        private const string CharacterIdKey = "characterID";
        private const string CharacterIdTypoKey = "charaterID";
        private const int PlayerIndex = -1;

        private void Awake()
        {
            _playerLanguage = LocalizationService.CurrentLanguage;
            dialogueChannel.AddListener<SpeechStartRequestEvent>(HandleDialogueRequest);
            dialogueChannel.AddListener<SpeechInputEvent>(HandleDialogueInput);
            settingChannel.AddListener<LanguageChangeEvent>(HandleLanguageChange);
        }

        private void OnDestroy()
        {
            dialogueChannel.RemoveListener<SpeechStartRequestEvent>(HandleDialogueRequest);
            dialogueChannel.RemoveListener<SpeechInputEvent>(HandleDialogueInput);
            settingChannel.RemoveListener<LanguageChangeEvent>(HandleLanguageChange);
        }

        private void HandleLanguageChange(LanguageChangeEvent obj)
        {
            _playerLanguage  = obj.Language;
        }

        private void HandleDialogueRequest(SpeechStartRequestEvent obj)
        {
            _positions = obj.Position;
            ShowDialogue(obj.DialogueID, obj.Position);
        }

        private void HandleDialogueInput(SpeechInputEvent obj)
        {
            if (_choices == null || _choices.Length == 0)
            {
                dialogueChannel.RaiseEvent(DialogueEvents.SpeechEndEvent);
                return;
            }

            ShowDialogue(_choices[obj.ChoiceIndex], _positions);
        }

        private void ShowDialogue(string id, SpeechPositionData[] positionDatas)
        {
            var text = GetText(id);
            _choices = GetNextChoices(id);

            if (!int.TryParse(speechSheet.GetValue(id, CharacterKey), out var characterIndex))
            {
                Debug.LogError(
                    $"[DialogueManager] Cannot parse {speechSheet.GetValue(id, CharacterKey)} to int!");
                return;
            }

            if (characterIndex == PlayerIndex)
            {
                if (_choices == null || _choices.Length == 0)
                    dialogueChannel.RaiseEvent(DialogueEvents.SpeechEndEvent);
                else
                    ShowDialogue(_choices[0], positionDatas);
                return;
            }

            if (positionDatas == null || characterIndex < 0 || characterIndex >= positionDatas.Length)
            {
                Debug.LogError(
                    $"[DialogueManager] Invalid character index {characterIndex} for dialogue {id}. Position count: {positionDatas?.Length ?? 0}");
                dialogueChannel.RaiseEvent(DialogueEvents.SpeechEndEvent);
                return;
            }

            var character = GetCharacter(id);
            dialogueChannel.RaiseEvent(
                DialogueEvents.SpeechShowEvent.Initializer(text, positionDatas[characterIndex], _playerLanguage, character));
        }

        private string GetText(string id)
        {
            var text = LocalizationService.GetSheetValue(speechSheet, id, _playerLanguage);
            text = LocalizationService.ReplaceSheetTextSeparators(text);
            return text;
        }

        private string[] GetNextChoices(string id)
        {
            var nextId = speechSheet.GetValue(id, GotoKey).Trim();
            if (string.IsNullOrEmpty(nextId))
                return null;

            var choices = Array.ConvertAll(nextId.Split('/'), p => p.Trim());
            if (choices.Length >= 2)
            {
                Debug.LogWarning(
                    $"[SpeechManager] Speech always auto-advances. Multiple goto choices found in '{id}', so only '{choices[0]}' will be used.");
                return choices;
            }

            if (!int.TryParse(speechSheet.GetValue(choices[0], CharacterKey), out _))
            {
                Debug.LogError($"[DialogueManager] Cannot parse {choices[0]} to int!");
                return null;
            }

            return choices;
        }

        private CharacterDataSO GetCharacter(string id)
        {
            if (characterDataList == null)
                return null;

            var characterId = GetCharacterId(id);
            if (string.IsNullOrWhiteSpace(characterId))
                return null;

            return characterDataList.GetCharacter(characterId, _playerLanguage);
        }

        private string GetCharacterId(string id)
        {
            if (speechSheet.headers == null)
                return null;

            if (speechSheet.headers.Contains(CharacterIdKey.ToUpper()))
                return speechSheet.GetValue(id, CharacterIdKey)?.Trim();

            if (speechSheet.headers.Contains(CharacterIdTypoKey.ToUpper()))
                return speechSheet.GetValue(id, CharacterIdTypoKey)?.Trim();

            return null;
        }
    }
}
