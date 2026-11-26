using Code.Core;
using Code.Missions.MissionLogics;
using Code.Rewards;
using Code.SaveSystem;
using Code.Setting;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.Missions
{
    [CreateAssetMenu(fileName = "Mission data", menuName = "SO/Mission/Data", order = 0)]
    public class MissionDataSO : LoadableDataSO, IFactory<MissionLogic>
    {
        public StatRewardDataSO rewardData;

        [SerializeField] private string textID;
        [SerializeField, TextArea, FormerlySerializedAs("objectiveFormat")]
        private string fallbackObjectiveFormat; //미션에 대한 설명
        [SerializeField, TextArea, FormerlySerializedAs("progressFormat")]
        private string fallbackProgressFormat; //현재 진행 상황

        [SerializeReference, SubclassSelector] private MissionLogic missionLogic;

        public MissionLogic GetInstance()
        {
            return missionLogic.Clone() as MissionLogic;
        }

        private string GetObjectiveFormat()
            => LocalizationService.Get(
                string.IsNullOrWhiteSpace(textID) ? string.Empty : $"{textID}_objective",
                fallbackObjectiveFormat);

        private string GetProgressFormat()
            => LocalizationService.Get(
                string.IsNullOrWhiteSpace(textID) ? string.Empty : $"{textID}_progress",
                fallbackProgressFormat);
        
        public string GetObjectiveDescription(MissionLogic logicInstance)
            => logicInstance.BindObjectiveDesc(GetObjectiveFormat());

        public string GetProgressDescription(MissionLogic logicInstance) 
            => $"{GetObjectiveDescription(logicInstance)} {logicInstance.BindProgress(GetProgressFormat())}";

#if UNITY_EDITOR
        public string bindObjectiveForEditor;

        public void OnValidate()
        {
            if (missionLogic == null) return;

            bindObjectiveForEditor = missionLogic.BindObjectiveDesc(GetObjectiveFormat());
        }
#endif
    }
}
