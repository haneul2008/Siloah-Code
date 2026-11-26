using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable
{
    public class Teleporter : MonoBehaviour
    {
        public UnityEvent OnTeleport;
        
        [SerializeField] private GameEventChannelSO uiEventChannel;
        [Space]
        [SerializeField] private Transform teleportEndPoint;
        [SerializeField] private float fadeDelay;
        [SerializeField] private bool restoreInputAfterFade;
        
        
        public void HandleTeleport(Collider other)
        { 
            uiEventChannel.RaiseEvent(UIEvents.UIFadeInOutEvent.Initializer(()=>Teleport(other.transform), restoreInputAfterFade, 0.1f));
        }

        private void Teleport(Transform target)
        {
            OnTeleport.Invoke();
            target.position = teleportEndPoint.position;
        }
    }
}
