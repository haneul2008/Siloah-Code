using Code.Missions;

namespace Code.UI.InGame.Models
{
    public readonly struct MissionViewData
    {
        public MissionDataSO Mission { get; }
        public MissionState? State { get; }
        public string ObjectiveDescription { get; }
        public string ProgressDescription { get; }
        public bool PlayEffect { get; }

        public MissionViewData(MissionDataSO mission, MissionState? state = null, string objectiveDescription = null, string progressDescription = null, bool playEffect = false)
        {
            Mission = mission;
            State = state;
            ObjectiveDescription = objectiveDescription;
            ProgressDescription = progressDescription;
            PlayEffect = playEffect;
        }
    }
}
