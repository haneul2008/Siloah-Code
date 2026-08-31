using Code.Extensions;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Dialogue
{
    public class DialogueTrigger : MonoBehaviour
    {
        public UnityEvent OnTriggerEnterEvent;
        public UnityEvent OnPrintEndEvent;
        
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [Space]
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private string dialogueID;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.IsSameLayer(targetLayer))
            {
                OnTriggerEnterEvent?.Invoke();
                dialogueChannel.RaiseEvent(DialogueEvents.DialogueStartRequestEvent.Initializer(dialogueID));
                Destroy(gameObject);
            }
        }
    }
}