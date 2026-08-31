using System.Collections.Generic;
using Code.Core;
using Code.Missions;
using Code.RewardSystem;
using Code.RewardSystem.Datas;
using Code.Stages.Enum;
using UnityEngine;

namespace Code.Stages
{
    [CreateAssetMenu(fileName = "StageDataSO", menuName = "SO/Stage/StageDataSO", order = 0)]
    public class StageDataSO : DisplayableSO
    {
        public string moveStagePointName;
        public SceneNameEnum sceneName;
        
        public bool isStage = true;
        
        public List<MissionDataSO> missions = new List<MissionDataSO>();
        
        #if UNITY_EDITOR
        [Header("Debug")]
        public bool isActive;
        #endif
    }
}