using DG.Tweening;
using EventSystem;
using Code.Players.Modules;
using UnityEngine;

namespace Feedbacks
{
    public class CameraZoomFeedback : Feedback
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;

        [SerializeField] private float addZoomValue = -10.0f;
        [SerializeField] private float duration = 1f;
        [SerializeField] private Ease easeType;

        [Header("Attack Action Data")]
        [SerializeField] private bool useAttackActionData;
        [SerializeField] private PlayerAttackComponent attackComponent;

        public override void PlayFeedback()
        {
            float appliedZoom = addZoomValue;
            float appliedDuration = duration;
            Ease appliedEase = easeType;

            if (useAttackActionData)
            {
                var actionData = attackComponent?.CurrentActionData;
                if (actionData == null || !actionData.useCameraZoomFeedback)
                    return;

                appliedZoom = actionData.cameraZoomFovDelta;
                appliedDuration = actionData.cameraZoomDuration;
                appliedEase = actionData.cameraZoomEase;
            }

            if (feedbackChannel == null || appliedDuration <= 0f || Mathf.Approximately(appliedZoom, 0f))
                return;

            var evt = FeedbackEvents.CameraZoomFeedbackEvent.Initializer(
                appliedZoom, appliedDuration, appliedEase);
            feedbackChannel.RaiseEvent(evt);
        }

        public override void StopFeedback()
        {
        }
    }
}
