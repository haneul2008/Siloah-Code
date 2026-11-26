using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable
{
    [RequireComponent(typeof(BoxCollider))]
    public class BoxTrigger : MonoBehaviour
    {
        public UnityEvent<Collider> OnTriggerEnterEvent;

        [SerializeField] private bool isClearTrigger;
        [SerializeField] private GameEventChannelSO stageChannel;
        [SerializeField] private bool isOneShot;
        
        private void OnTriggerEnter(Collider other)
        {
            if(isClearTrigger)        
                stageChannel?.RaiseEvent(StageEvents.StageClearEvent);
                
            OnTriggerEnterEvent?.Invoke(other);

            if(isOneShot)
                gameObject.SetActive(false);
        }
    }
}