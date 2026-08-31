using Code.Timelines;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace EventSystem
{
    public static class TimelineEvents
    {
        public static readonly PlayTimelineEvent PlayTimelineEvent = new PlayTimelineEvent();
        public static readonly StopTimelineEvent StopTimelineEvent = new StopTimelineEvent();
        public static readonly EndTimelineEvent EndTimelineEvent = new EndTimelineEvent();
    }

    public class PlayTimelineEvent : GameEvent
    {
        public TimelineAsset timelineAsset;
        public DirectorWrapMode wrapMode;
        
        public PlayTimelineEvent Initializer(TimelineAsset timelineAsset,
            DirectorWrapMode wrapMode = DirectorWrapMode.None)
        {
            this.timelineAsset = timelineAsset;
            this.wrapMode = wrapMode;
            return this;
        }
    }
    
    public class StopTimelineEvent : GameEvent
    { }
    
    public class EndTimelineEvent : GameEvent
    { }
}