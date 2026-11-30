using EventSystem;
using DependencyInjection.Runtime;
using GondrLib.ObjectPool.RunTime;
using Input;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.UI.InGame.Conversation.Speech
{
    public class SpeechUIController : MonoBehaviour
    {
        [SerializeField] private PoolItemSO speechItem;
        [SerializeField] private GameEventChannelSO speechChannel;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private UIInputSO uiInput;
        [Inject] private PoolManagerMono _poolManager;

        private Transform _currentSpeaking;
        private SpeechBox _currentSpeechBox;

        private void Awake()
        {
            speechChannel.AddListener<SpeechShowEvent>(HandleSpeechShow);
            speechChannel.AddListener<SpeechEndEvent>(HandleSpeechEnd);
        }

        private void OnDestroy()
        {
            speechChannel.RemoveListener<SpeechShowEvent>(HandleSpeechShow);
            speechChannel.RemoveListener<SpeechEndEvent>(HandleSpeechEnd);
        }

        private void HandleSpeechShow(SpeechShowEvent obj)
        {
            if (_currentSpeaking == obj.Position.Transform)
            {
                _currentSpeechBox.OnChoice -= HandleChoice;
                _currentSpeechBox.OnChoice += HandleChoice;
                _currentSpeechBox.SetSpeech(obj.Text, obj.Position.Transform, obj.Position.Height, obj.Language, obj.Character);
                // uiChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(true, false));
                return;
            }

            if (_currentSpeechBox != null)
            {
                _currentSpeechBox.OnChoice -= HandleChoice;
                _currentSpeechBox.EndSpeech();
            }

            var speech = _poolManager.Pop<SpeechBox>(speechItem);
            speech.transform.SetParent(transform);
            speech.SetSpeech(obj.Text, obj.Position.Transform, obj.Position.Height, obj.Language, obj.Character);
            // uiChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(true, false));
            speech.OnChoice += HandleChoice;

            _currentSpeaking = obj.Position.Transform;
            _currentSpeechBox = speech;
        }
        
        private void HandleChoice(int idx, SpeechBox speechBox)
        {
            speechBox.OnChoice -= HandleChoice;
            speechChannel.RaiseEvent(DialogueEvents.SpeechInputEvent.Initializer(idx));
        }

        private void HandleSpeechEnd(SpeechEndEvent obj)
        {
            _currentSpeaking = null;
            if (_currentSpeechBox != null)
            {
                _currentSpeechBox.OnChoice -= HandleChoice;
                _currentSpeechBox.EndSpeech();
            }
            _currentSpeechBox = null;
            // uiChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(true, true));
        }
    }
}
