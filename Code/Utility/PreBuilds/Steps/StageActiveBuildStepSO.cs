using System.Collections.Generic;
using Code.Stages;
using UnityEngine;

namespace Code.Utility.PreBuilds.Runtime.Steps
{
    [CreateAssetMenu(fileName = "StageActive_BuildStepData", menuName = "SO/PreBuild/StageActive", order = 0)]
    public class StageActiveBuildStepSO : AutoPreBuildStepSO
    {
        [field: SerializeField] public override int ExecutionOrder { get; protected set; }
        [field: SerializeField] public override string StepName { get; protected set; }

        [SerializeField] private StageActiveManagerSO stageActiveManager;
        [SerializeField] private List<StageDataSO> activeStageDataList;

        public override bool Execute()
        {
            stageActiveManager.SetLastStageData(null);
            stageActiveManager.ActiveStageDataList.Clear();
            stageActiveManager.ActiveStageDataList.AddRange(activeStageDataList);

            return stageActiveManager.LastStageData == null &&
                   stageActiveManager.ActiveStageDataList.Count == activeStageDataList.Count;
        }
    }
}