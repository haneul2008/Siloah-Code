using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable
{
    public class InteractObject : MonoBehaviour, IInteractable
    {
        [Header("Events")]
        [Tooltip("상호작용할 수 있는 포커싱이 되었을 때")] public UnityEvent OnHighlight;
        [Tooltip("포커싱이 풀렸을 때")] public UnityEvent OnUnhighlight;
        [Tooltip("상호작용을 하였을 때")] public UnityEvent<Vector3> OnInteracted;

        [field:Header("References")]
        [field: SerializeField] public float InteractionUIOffsetYPos { get; private set; }
        public Transform Transform => transform;

        public virtual void Select(bool isSelect)
        {
            if (isSelect)
                OnHighlight.Invoke();
            else
                OnUnhighlight.Invoke();
        }

        public virtual void Interact(Transform owner)
        {
            Vector3 interactionPos = owner.position;
            interactionPos.y += InteractionUIOffsetYPos;
            
            OnInteracted?.Invoke(interactionPos);
        }
    }
}