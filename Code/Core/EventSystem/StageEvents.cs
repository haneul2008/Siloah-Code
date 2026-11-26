using Code.Explorations.Core;
using Code.Stages;

namespace EventSystem
{
    public static class StageEvents
    {
        public static readonly ActiveStageEvent ActiveStageEvent = new ActiveStageEvent();
        public static readonly AreaUnlockRequestEvent AreaUnlockRequestEvent = new AreaUnlockRequestEvent();
        public static readonly AreaUnlockEvent AreaUnlockEvent = new AreaUnlockEvent();
        public static readonly StageClearEvent StageClearEvent = new StageClearEvent();
    }
        
    public class ActiveStageEvent : GameEvent
    {
        public StageDataSO stageData;

        public ActiveStageEvent Initializer(StageDataSO stageData)
        {
            this.stageData = stageData;
            return this;
        }
    }

    public class AreaUnlockRequestEvent : GameEvent
    {
        public AreaDataSO targetArea;

        public AreaUnlockRequestEvent Initializer(AreaDataSO targetArea)
        {
            this.targetArea = targetArea;
            return this;
        }
    }
    
    public class AreaUnlockEvent : GameEvent
    {
        public AreaDataSO targetArea;

        public AreaUnlockEvent Initializer(AreaDataSO targetArea)
        {
            this.targetArea = targetArea;
            return this;
        }
    }

    public class StageClearEvent : GameEvent
    {
    }
}