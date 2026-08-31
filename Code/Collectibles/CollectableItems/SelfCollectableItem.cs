using Code.Interactable;
using UnityEngine;

namespace Code.Collectibles.CollectableItems
{
    public abstract class SelfCollectableItem : CollectableItem, IInteractable
    {
        public Transform Transform => transform;
        [field: SerializeField] public float InteractionUIOffsetYPos { get; private set; } = 0.8f;

        public abstract override void CollectComplete();
        public abstract void Select(bool isSelect);

        public virtual void Interact(Transform owner)
        {
            StartCollecting(owner);
        }
    }
}