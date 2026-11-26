using System;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable
{
    public class DialogMessageInteractObject : InteractObject
    {
        public UnityEvent OnDialogFinished;
        [SerializeField] private GameEventChannelSO uiCahnnel;
        
        private void HandleDialogEnd(DialogueEndEvent @event)
        {
            throw new NotImplementedException();
        }
        
        public override void Interact(Transform owner)
        {
            base.Interact(owner);
        }
    }
}