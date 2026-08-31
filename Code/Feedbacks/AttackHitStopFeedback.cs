using Code.Players.Modules;
using EventSystem;
using UnityEngine;

namespace Feedbacks
{
    public class AttackHitStopFeedback : Feedback
    {
        [SerializeField] private PlayerAttackComponent attackComponent;
        [SerializeField] private GameEventChannelSO feedbackChannel;

        [Header("Condition")]
        [SerializeField] private bool playOnlyOnNormalHit;

        [Header("Attack Action Data")]
        [Tooltip("켜면 AttackActionDataSO의 콤보 단계별 히트스톱/FOV 값을 사용합니다.")]
        [SerializeField] private bool useAttackActionData;

        [Header("Time Stop")]
        [SerializeField, Range(0f, 1f)] private float timeScale = 0.08f;
        [SerializeField] private float duration = 0.05f;

        public override void PlayFeedback()
        {
            if (attackComponent == null || !attackComponent.IsLastAttackSuccess ||
                attackComponent.CurrentActionData?.attackData == null || ShouldSkipSpecialHit())
                return;

            var actionData = attackComponent.CurrentActionData;
            float appliedTimeScale = timeScale;
            float appliedDuration = duration;

            if (useAttackActionData)
            {
                if (!actionData.useHitStopFeedback)
                    return;

                appliedTimeScale = actionData.hitStopTimeScale;
                appliedDuration = actionData.hitStopDuration;
            }

            if (appliedDuration <= 0f)
                return;

            feedbackChannel.RaiseEvent(
                FeedbackEvents.TimeStopFeedbackEvent.Initializer(appliedTimeScale, appliedDuration));

            if (useAttackActionData && actionData.useCameraZoomFeedback &&
                actionData.cameraZoomDuration > 0f &&
                !Mathf.Approximately(actionData.cameraZoomFovDelta, 0f))
            {
                feedbackChannel.RaiseEvent(FeedbackEvents.CameraZoomFeedbackEvent.Initializer(
                    actionData.cameraZoomFovDelta,
                    actionData.cameraZoomDuration,
                    actionData.cameraZoomEase));
            }
        }

        public override void StopFeedback()
        {
        }

        private bool ShouldSkipSpecialHit()
        {
            return playOnlyOnNormalHit &&
                   (attackComponent.HasCurrentAttackKill ||
                    attackComponent.IsCurrentAttackCritical ||
                    attackComponent.IsCurrentAttackPower ||
                    attackComponent.IsCurrentAttackFinisher);
        }
    }
}
