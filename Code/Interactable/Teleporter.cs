using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable
{
    public class Teleporter : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiEventChannel;
        [Space]
        [SerializeField] private Transform teleportEndPoint;
        [SerializeField] private float fadeDelay;
        public UnityEvent OnTeleport;
        
        
        public void HandleTeleport(Collider other)
        { 
            uiEventChannel.RaiseEvent(UIEvents.UIFadeInOutEvent.Initializer(()=>Teleport(other.transform), false, 0.1f));
        }

        private void Teleport(Transform target)
        {
            OnTeleport.Invoke();
            target.position = teleportEndPoint.position;
        }
    }
}
