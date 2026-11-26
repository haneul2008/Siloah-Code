using System.Collections.Generic;
using EventSystem;
using Input;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Code.Timelines
{
    public class TimelineManager : MonoBehaviour
    {
        [SerializeField] private PlayerInputSO playerInput;
        [SerializeField] private UIInputSO uiInput;
        [Space]
        [SerializeField] private GameEventChannelSO timelineChannel;
        [SerializeField] private PlayableDirector director;
        [Space]
        [SerializeField] private TimelineAsset[] timelineInfoData;
        
        private HashSet<TimelineAsset> _timelineAssetHash;

        private void Awake()
        {
            _timelineAssetHash = new HashSet<TimelineAsset>();
            
            foreach (var timelineInfo in timelineInfoData)
                _timelineAssetHash.Add(timelineInfo);
            
            timelineChannel.AddListener<PlayTimelineEvent>(HandlePlayTimeline);
            timelineChannel.AddListener<StopTimelineEvent>(HandleStopTimeline);
        }

        private void OnDestroy()
        {
            timelineChannel.RemoveListener<PlayTimelineEvent>(HandlePlayTimeline);
            timelineChannel.RemoveListener<StopTimelineEvent>(HandleStopTimeline);
        }

        private void HandlePlayTimeline(PlayTimelineEvent evt)
        {
            if (_timelineAssetHash.Contains(evt.timelineAsset) == false)
            {
                Debug.LogError($"Invalid timeline action type: {evt.timelineAsset?.name}");
                return;
            }

            director.Stop();
            director.extrapolationMode = evt.wrapMode;
            director.playableAsset = evt.timelineAsset;
            director.time = 0d;
            director.Play();
            
            //Timeline 실행 중일 땐 키 안 먹히도록 설정
            playerInput.SetEnabled(false);
            uiInput.SetEnabled(false);
        }
        
        private void HandleStopTimeline(StopTimelineEvent evt)
        {
            director.Stop();
            
            //Timeline 종료 시 다시 활성화
            playerInput.SetEnabled(true);
            uiInput.SetEnabled(true);
        }
        
        public void OnEndTimeline()
        {
            playerInput.SetEnabled(true);
            uiInput.SetEnabled(true);
            
            timelineChannel.RaiseEvent(TimelineEvents.EndTimelineEvent);
        }
    }
}
