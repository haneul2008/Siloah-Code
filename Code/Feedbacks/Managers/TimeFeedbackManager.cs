using System.Collections;
using Code.UI.UIStateMachine;
using EventSystem;
using UnityEngine;

namespace Code.Feedbacks.Managers
{
    public class TimeFeedbackManager : FeedbackManager
    {
        [SerializeField] GameEventChannelSO uiChannel;
        [SerializeField] private float defaultTimeScale = 1.0f;
        
        private Coroutine _timeScaleChangeCoroutine;
        private bool _hasActiveTimeFeedback;
        
        private void Awake()
        {
            feedbackChannel.AddListener<TimeStopFeedbackEvent>(HandleTimeStopEvent);
            uiChannel.AddListener<UIStateChangeEndedEvent>(HandleUIChangeEvent);
        }

        private void OnDestroy()
        {
            uiChannel.RemoveListener<UIStateChangeEndedEvent>(HandleUIChangeEvent);
            feedbackChannel.RemoveListener<TimeStopFeedbackEvent>(HandleTimeStopEvent);
        }

        private void HandleTimeStopEvent(TimeStopFeedbackEvent evt)
        {
            if (_hasActiveTimeFeedback && evt.changeTimeScale >= Time.timeScale)
                return;

            TryStopCoroutine();
            
            Time.timeScale = evt.changeTimeScale;
            _hasActiveTimeFeedback = true;
            _timeScaleChangeCoroutine = StartCoroutine(WaitToDefaultTimeScale(evt.duration));
        }
        
        private void HandleUIChangeEvent(UIStateChangeEndedEvent evt)
        {
            if (evt.NewState is IMainUIState mainUIState)
            {
                if(mainUIState.DoesStop)
                {
                    TryStopCoroutine();
                }
            }
        }

        private IEnumerator WaitToDefaultTimeScale(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            
            if(Time.timeScale != 0)
                Time.timeScale = defaultTimeScale;
            _hasActiveTimeFeedback = false;
            _timeScaleChangeCoroutine = null;
        }
        
        private void TryStopCoroutine()
        {
            if (_timeScaleChangeCoroutine != null)
            {
                StopCoroutine(_timeScaleChangeCoroutine);
                _timeScaleChangeCoroutine = null;
            }
            _hasActiveTimeFeedback = false;
        }
    }
}
