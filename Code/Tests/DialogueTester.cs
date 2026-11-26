using Code.Dialogue;
using EventSystem;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.Tests
{
    public class DialogueTester : MonoBehaviour
    {
        [SerializeField] private string speechId;
        [SerializeField] private string dialogueId;
        [SerializeField] private string fragmentId;
        [SerializeField] private SpeechPositionData[] positionDatas;
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private GameEventChannelSO statusChannel;

        [Header("Interaction Boxes")] [SerializeField]
        private string interactionActionName;

        [SerializeField] private Transform target;
        [SerializeField] private GameEventChannelSO uiChannel;

        public void Update()
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
                dialogueChannel.RaiseEvent(
                    DialogueEvents.SpeechStartRequestEvent.Initializer(speechId, positionDatas));
            if (Keyboard.current.oKey.wasPressedThisFrame)
                dialogueChannel.RaiseEvent(
                    DialogueEvents.DialogueStartRequestEvent.Initializer(dialogueId));
            if (Keyboard.current.yKey.wasPressedThisFrame)
            {
                dialogueChannel.RaiseEvent(DialogueEvents.FragmentShowRequestEvent.Initializer(fragmentId));
            }
            if (Keyboard.current.iKey.wasPressedThisFrame)
                uiChannel.RaiseEvent(UIEvents.InteractionShowEvent.Initializer(interactionActionName, target));
            if (Keyboard.current.uKey.wasPressedThisFrame)
                uiChannel.RaiseEvent(UIEvents.InteractionHideEvent.Initializer(target));
            // if (Keyboard.current.fKey.wasPressedThisFrame)
            // {
            //     statusChannel.RaiseEvent(StatusEvents.BurnGaugeEvent.Initializer(1, 5, target));
            // }
        }
#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (positionDatas == null)
                return;

            Gizmos.color = Color.red;
            foreach (var positionData in positionDatas)
            {
                if (positionData.Transform == null)
                    continue;

                Gizmos.DrawLine(positionData.Transform.position, positionData.WorldPosition);
                Gizmos.DrawSphere(positionData.WorldPosition, 0.1f);
            }
        }
#endif
    }
}
