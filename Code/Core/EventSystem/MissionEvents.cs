using Code.Missions;
using Code.Missions.MissionLogics;
using Code.Stages;
using EventSystem;

namespace Code.Core.EventSystem
{
    public static class MissionEvents
    {
        public static readonly MissionStateChangeEvent MissionStateChangeEvent = new MissionStateChangeEvent();
        public static readonly MissionActiveEvent MissionActiveEvent = new MissionActiveEvent();
        public static readonly MissionResultRequestEvent MissionResultRequestEvent = new MissionResultRequestEvent();
        public static readonly MissionProgressChangeEvent MissionProgressChangeEvent = new MissionProgressChangeEvent();
        public static readonly MissionObjectiveDescChangeEvent MissionObjectiveDescChangeEvent = new MissionObjectiveDescChangeEvent();
    }

    public class MissionStateChangeEvent : GameEvent
    {
        public MissionDataSO targetMission;
        public MissionState state;

        public MissionStateChangeEvent Initializer(MissionDataSO targetMission, MissionState state)
        {
            this.targetMission = targetMission;
            this.state = state;
            return this;
        }
    }

    public class MissionActiveEvent : GameEvent
    {
        public StageDataSO targetStage;
        public MissionDataSO targetMission;

        public MissionActiveEvent Initializer(StageDataSO targetStage, MissionDataSO targetMission)
        {
            this.targetStage = targetStage;
            this.targetMission = targetMission;
            return this;
        }
    }

    public class MissionResultRequestEvent : GameEvent
    {
    }

    public class MissionObjectiveDescChangeEvent : GameEvent
    {
        public MissionDataSO targetMission;
        public string objectiveDesc;

        public MissionObjectiveDescChangeEvent Initializer(MissionDataSO targetMission, string objectiveDesc)
        {
            this.targetMission = targetMission;
            this.objectiveDesc = objectiveDesc;
            return this;
        }
    }
    
    public class MissionProgressChangeEvent : GameEvent
    {
        public MissionDataSO targetMission;
        public string progressDesc;

        public MissionProgressChangeEvent Initializer(MissionDataSO targetMission, string progressDesc)
        {
            this.targetMission = targetMission;
            this.progressDesc = progressDesc;
            return this;
        }
    }
}