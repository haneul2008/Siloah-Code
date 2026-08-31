using System;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Dialogue
{
    public class DialoguePrintHandler : MonoBehaviour
    {
        public UnityEvent OnPrintEndEvent;
        
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [Space]
        [SerializeField] private string dialogueID;
        [Space]
        [SerializeField] private float delayPrintEndEvent;
        [SerializeField] private bool isOnes;
        
        private bool _isOnes;

        private void Awake()
        {
            dialogueChannel.AddListener<DialogueEndEvent>(OnDialogueEnd);
        }

        private void OnDestroy()
        {
            dialogueChannel.RemoveListener<DialogueEndEvent>(OnDialogueEnd);
        }
        
        private async void OnDialogueEnd(DialogueEndEvent evt)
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

        public void OnDialoguePrint()
        {
            if(_isOnes)
                return;
            
            if (isOnes)
            {
                _isOnes = true;
            }
                
            dialogueChannel.RaiseEvent(DialogueEvents
                .DialogueStartRequestEvent.Initializer(dialogueID));
        }
    }
}