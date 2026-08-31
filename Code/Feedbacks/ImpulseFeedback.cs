using Code.Contexts.Combats;
using Code.Entities.Modules;
using Code.Modules;
using Code.Players.Modules;
using EventSystem;
using Feedbacks.Contexts;
using UnityEngine;

namespace Feedbacks
{
    public class ImpulseFeedback : Feedback
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private ImpulseFeedbackDataSO impulseData;
        [SerializeField] private bool useModuleLookDir = false;

        [Header("Attack Action Data")]
        [SerializeField] private bool useAttackActionData;
        [SerializeField] private PlayerAttackComponent attackComponent;

        [SerializeField] private ModuleOwner owner;
        [SerializeField] private Vector3 impulseDirection;

        public void SetUpFeedback(IDamageContext context, int _)
        {
            if (context.Attacker?.AttackerTrm != null)
            {
                float hitDirection = transform.position.x - context.Attacker.AttackerTrm.position.x;
                if (!Mathf.Approximately(hitDirection, 0f))
                    impulseDirection = hitDirection > 0f ? Vector3.right : Vector3.left;
            }
        }
        
        [ContextMenu("Test")]
        public override void PlayFeedback()
        {
            ImpulseFeedbackDataSO dataToPlay = impulseData;
            if (useAttackActionData)
            {
                var actionData = attackComponent?.CurrentActionData;
                if (actionData == null || !actionData.useImpulseFeedback || actionData.impulseData == null)
                    return;

                dataToPlay = actionData.impulseData;
            }

            if (feedbackChannel == null || dataToPlay == null)
                return;

            if (useModuleLookDir)
            {
                var render = owner.GetModule<EntityRenderer>();
                if (render != null)
                {
                    impulseDirection = render.IsFacingRight ? Vector3.right : Vector3.left; 
                }
            }

            var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(dataToPlay, impulseDirection);
            feedbackChannel.RaiseEvent(evt);
        }

        public override void StopFeedback()
        {
        }
    }
}
