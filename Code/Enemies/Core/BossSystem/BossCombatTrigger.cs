using Code.Cameras;
using Code.Combat;
using EventSystem;
using UnityEngine;
using System.Collections;
using Feedbacks;
using UnityEngine.Timeline;

namespace Code.Enemies.Core.BossSystem
{
    public class BossCombatTrigger : CombatTrigger
    {
        [SerializeField] private Boss boss;
        
        [SerializeField] private CinemachineCamOwner targetCam;
        [SerializeField] private GameEventChannelSO cameraChannel;
        [SerializeField] private GameEventChannelSO bossChannel;
        [SerializeField] private GameEventChannelSO timelineChannel;
        [SerializeField] private TimelineAsset cutsceneTimeline;
        [SerializeField] private FeedbackPlayer cutsceneLandingFeedback;
        [SerializeField, Min(0f)] private float cutsceneLandingTime;

        private Coroutine _landingRoutine;

        private void Awake()
        {
            if (timelineChannel == null) return;
            timelineChannel.AddListener<PlayTimelineEvent>(HandleTimelineStarted);
            timelineChannel.AddListener<StopTimelineEvent>(HandleTimelineStopped);
        }

        private void OnDestroy()
        {
            if (timelineChannel == null) return;
            timelineChannel.RemoveListener<PlayTimelineEvent>(HandleTimelineStarted);
            timelineChannel.RemoveListener<StopTimelineEvent>(HandleTimelineStopped);
        }

        private void HandleTimelineStarted(PlayTimelineEvent evt)
        {
            if (cutsceneTimeline == null || evt.timelineAsset != cutsceneTimeline || cutsceneLandingFeedback == null)
                return;

            CancelLandingRoutine();
            _landingRoutine = StartCoroutine(PlayLandingAtTimelineTime());
        }

        private IEnumerator PlayLandingAtTimelineTime()
        {
            yield return new WaitForSeconds(cutsceneLandingTime);
            _landingRoutine = null;
            cutsceneLandingFeedback.PlayFeedbacks();
        }

        private void HandleTimelineStopped(StopTimelineEvent _) => CancelLandingRoutine();

        private void CancelLandingRoutine()
        {
            if (_landingRoutine == null) return;
            StopCoroutine(_landingRoutine);
            _landingRoutine = null;
        }

        protected override void StartCombat()
        {
            base.StartCombat();
            var evt = BossEvents.BossStageStartEvent.Initializer(boss);
            bossChannel.RaiseEvent(evt);
        }
        
        public void EndTimeline()
        {
            CancelLandingRoutine();
            bossChannel.RaiseEvent(BossEvents.BossCutSceneEndEvent);
            cameraChannel.RaiseEvent(CameraEvents.FollowCamChangeEvent.Initializer(targetCam, true));
            boss.ActiveAI();
        }
    }
}
