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
#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (positionDatas == null)
                return;

            Gizmos.color = Color.cyan;

            foreach (var positionData in positionDatas)
            {
                if (positionData.Transform == null)
                    continue;

                Gizmos.DrawLine(positionData.Transform.position, positionData.WorldPosition);
                Gizmos.DrawSphere(positionData.WorldPosition, 0.1f);
            }

            Gizmos.color = Color.white;
        }
#endif
    }
}
