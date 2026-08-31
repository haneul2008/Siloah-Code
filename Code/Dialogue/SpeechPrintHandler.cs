using System;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Dialogue
{
    public class SpeechPrintHandler : MonoBehaviour
    {
        public UnityEvent OnPrintEndEvent;

        [SerializeField] private GameEventChannelSO dialogueChannel;
        [Space]
        [SerializeField] private string speechID;
        [SerializeField] private SpeechPositionData[] positionDatas;
        [Space]
        [SerializeField] private float delayPrintEndEvent;
        [SerializeField] private bool isOnes;

        private bool _isOnes;

        private void Awake()
        {
            dialogueChannel.AddListener<SpeechEndEvent>(OnSpeechEnd);
        }

        private void OnDestroy()
        {
            dialogueChannel.RemoveListener<SpeechEndEvent>(OnSpeechEnd);
        }

        private async void OnSpeechEnd(SpeechEndEvent evt)
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(delayPrintEndEvent);
                OnPrintEndEvent?.Invoke();
            }
            catch (Exception)
            {
                // ignored
            }
        }

        public void OnSpeechPrint()
        {
            if (_isOnes)
                return;

            if (isOnes)
            {
                _isOnes = true;
            }

            dialogueChannel.RaiseEvent(
                DialogueEvents.SpeechStartRequestEvent.Initializer(speechID, positionDatas));
        }
    }
}
