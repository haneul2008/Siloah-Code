using Code.Interactable;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Collectibles.CollectableItems
{
    public abstract class SelfCollectableItem : CollectableItem, IInteractable
    {
        public UnityEvent OnSelectedEvent;
        public UnityEvent OnSelectionCanceledEvent;
        
        public Transform Transform => transform;
        [field: SerializeField] public float InteractionUIOffsetYPos { get; private set; } = 0.8f;

        public abstract override void CollectComplete();

        public virtual void Select(bool isSelect)
        {
            if(isSelect)
                OnSelectedEvent?.Invoke();
            else
                OnSelectionCanceledEvent?.Invoke();
        }

        public virtual void Interact(Transform owner)
        {
            StartCollecting(owner);
        }
    }
}