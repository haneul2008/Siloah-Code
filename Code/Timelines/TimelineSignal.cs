    using System;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Code.Timelines
{
    public class TimelineSignal : MonoBehaviour
    {
        public UnityEvent OnStartTimelineEvent;
        
        [SerializeField] private GameEventChannelSO timelineChannel;
        [SerializeField] private TimelineAsset timelineAsset;
        [Space]
        [SerializeField] private DirectorWrapMode wrapMode = DirectorWrapMode.None;
        [SerializeField] private float delay;
        
        public async void SendPlayTimelineSignal()
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(delay);
            
                var evt = TimelineEvents.PlayTimelineEvent.Initializer(timelineAsset, wrapMode);
                timelineChannel.RaiseEvent(evt);
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }
    }
}