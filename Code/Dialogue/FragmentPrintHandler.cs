using System;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Dialogue
{
    public class FragmentPrintHandler : MonoBehaviour
    {
        public UnityEvent OnPrintEndEvent;
        
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [Space]
        [SerializeField] private string fragmentID;
        [Space]
        [SerializeField] private float delayPrintEndEvent;
        [SerializeField] private bool isOnes;
        
        private bool _isOnes;

        private void Awake()
        {
            dialogueChannel.AddListener<FragmentEndEvent>(OnFragmentEnd);
        }

        private void OnDestroy()
        {
            dialogueChannel.RemoveListener<FragmentEndEvent>(OnFragmentEnd);
        }
        
        private async void OnFragmentEnd(FragmentEndEvent evt)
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

        public void OnFragmentPrint()
        {
            if(_isOnes)
                return;
            
            if (isOnes)
            {
                _isOnes = true;
            }
                
            dialogueChannel.RaiseEvent(DialogueEvents.FragmentShowRequestEvent.Initializer(fragmentID));
        }
    }
}