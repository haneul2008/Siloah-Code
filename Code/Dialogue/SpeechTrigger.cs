using Code.Extensions;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Dialogue
{
    public class SpeechTrigger : MonoBehaviour
    {
        public UnityEvent OnTriggerEnterEvent;

        [SerializeField] private GameEventChannelSO dialogueChannel;
        [Space]
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private string speechID;
        [SerializeField] private SpeechPositionData[] positionDatas;
        [SerializeField] private bool isOnes = true;

        private bool _isOnes;

        private void OnTriggerEnter(Collider other)
        {
            if (_isOnes)
                return;

            if (!other.gameObject.IsSameLayer(targetLayer))
                return;

            if (isOnes)
            {
                _isOnes = true;
            }

            OnTriggerEnterEvent?.Invoke();
            dialogueChannel.RaiseEvent(
                DialogueEvents.SpeechStartRequestEvent.Initializer(speechID, positionDatas));

            if (isOnes)
                Destroy(gameObject);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (positionDatas == null)
                return;

            Gizmos.color = Color.cyan;

            foreach (var positionData in positionDatas)
            {
                if (positionData.Transform == null)
                    continue;

                Gizmos.DrawLine(positionData.Transform.position, positionData.WorldPosition);
                Gizmos.DrawSphere(positionData.WorldPosition, 0.1f);
            }

            Gizmos.color = Color.white;
        }
#endif
    }
}
