using Code.Core;
using Code.Missions.MissionLogics;
using Code.Rewards;
using Code.SaveSystem;
using UnityEngine;

namespace Code.Missions
{
    [CreateAssetMenu(fileName = "Mission data", menuName = "SO/Mission/Data", order = 0)]
    public class MissionDataSO : LoadableDataSO, IFactory<MissionLogic>
    {
        public StatRewardDataSO rewardData;

        [SerializeField] private string objectiveFormat; //미션에 대한 설명
        [SerializeField] private string progressFormat; //현재 진행 상황

        [SerializeReference, SubclassSelector] private MissionLogic missionLogic;

        public MissionLogic GetInstance()
        {
            return missionLogic.Clone() as MissionLogic;
        }
        
        public string GetObjectiveDescription(MissionLogic logicInstance)
            => logicInstance.BindObjectiveDesc(objectiveFormat);

        public string GetProgressDescription(MissionLogic logicInstance) 
            => $"{GetObjectiveDescription(logicInstance)} {logicInstance.BindProgress(progressFormat)}";

#if UNITY_EDITOR
        public string bindObjectiveForEditor;

        public void OnValidate()
        {
            if (missionLogic == null) return;

            bindObjectiveForEditor = missionLogic.BindObjectiveDesc(objectiveFormat);
        }
#endif
    }
}