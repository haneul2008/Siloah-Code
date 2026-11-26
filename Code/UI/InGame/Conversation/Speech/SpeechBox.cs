using System;
using Code.Dialogue;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EasyTextEffects;
using GondrLib.ObjectPool.RunTime;
using Code.Setting;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Conversation.Speech
{
    public class SpeechBox : MonoBehaviour, IPoolable
    {
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI speechText;
        [SerializeField] private UIViewElement element;
        [SerializeField] private TextEffect textEffect;
        [SerializeField] private float autoDelay;
        [SerializeField] private float delayAdded = 0f;
        [SerializeField] private float koreanCharsPerSecond = 15f;
        [SerializeField] private float englishCharsPerSecond = 25f;
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => this ? gameObject : null;
        private Pool _pool;

        private Transform _target;
        private float _height;
        private float _currentAutoDelay;
        private string _currentCharacterStyleState;
        
        public Action<int, SpeechBox> OnChoice;

        public async void EffectEnded()
        {
            await UniTask.WaitForSeconds(_currentAutoDelay);
            OnChoice?.Invoke(0, this);
        }
        
        private void LateUpdate()
        {
            if (_target == null)
                return;

            transform.position = _target.position + Vector3.up * _height;
        }

        public void SetSpeech(string speech, Transform target, float height, LanguageType language, CharacterDataSO characterData)
        {
            _target = target;
            _height = height;
            transform.position = target.position + Vector3.up * _height;
            ApplyCharacterStyleState(characterData);
            if (nameText != null)
                nameText.text = characterData?.CharacterName ?? string.Empty;
            speechText.text = speech;
            _currentAutoDelay = CalculateAutoDelay(speech, language);
            element.RemoveState(UIStringKeys.HideKey).Forget();
            textEffect.Refresh();
        }

        public async void EndSpeech()
        {
            await element.AddState(UIStringKeys.HideKey);
            _pool.Push(this);
        }

        public void SetUpPool(Pool pool)
        {
            _pool = pool;
        }

        public void ResetItem()
        {
            _currentAutoDelay = autoDelay;
            SetImmediateHiddenState();
            ClearCharacterStyleState();
            if (nameText != null)
                nameText.text = string.Empty;
            speechText.text = string.Empty;
            element.AddState(UIStringKeys.HideKey).Forget();
        }

        private void SetImmediateHiddenState()
        {
            var localScale = transform.localScale;
            transform.localScale = new Vector3(localScale.x, 0f, localScale.z);
        }

        private void ApplyCharacterStyleState(CharacterDataSO characterData)
        {
            var nextCharacterStyleState = characterData?.characterId?.Trim();
            if (_currentCharacterStyleState == nextCharacterStyleState)
                return;

            ClearCharacterStyleState();

            if (string.IsNullOrEmpty(nextCharacterStyleState))
                return;

            _currentCharacterStyleState = nextCharacterStyleState;
            element.AddState(_currentCharacterStyleState, 0).Forget();
        }

        private void ClearCharacterStyleState()
        {
            if (string.IsNullOrEmpty(_currentCharacterStyleState))
                return;

            element.RemoveState(_currentCharacterStyleState).Forget();
            _currentCharacterStyleState = null;
        }

        private float CalculateAutoDelay(string speech, LanguageType language)
        {
            var visibleCharacterCount = CountVisibleCharacters(speech);
            if (visibleCharacterCount <= 0)
                return autoDelay;

            var charsPerSecond = language == LanguageType.en ? englishCharsPerSecond : koreanCharsPerSecond;
            if (charsPerSecond <= 0f)
                return autoDelay;

            var calculatedDelay = visibleCharacterCount / charsPerSecond;
            calculatedDelay += delayAdded;
            return calculatedDelay;
        }

        private static int CountVisibleCharacters(string speech)
        {
            if (string.IsNullOrEmpty(speech))
                return 0;

            var count = 0;
            var inTag = false;
            foreach (var c in speech)
            {
                if (c == '<')
                {
                    inTag = true;
                    continue;
                }

                if (inTag)
                {
                    if (c == '>')
                        inTag = false;
                    continue;
                }

                if (char.IsWhiteSpace(c))
                    continue;

                count++;
            }

            return count;
        }
    }
}
