using System;
using System.Collections.Generic;
using System.Linq;
using Code.SaveSystem;
using UnityEngine;

namespace Code.Missions
{
    [Serializable]
    public class MissionProgressData
    {
        public string missionId;
        public bool isCompleted;
    }
    
    [Serializable]
    public class StageMissionProgressData
    {
        public string stageId;
        public List<MissionProgressData> missions = new List<MissionProgressData>();
    }
    
    [Serializable]
    public class StageMissionProgressWrapperData : SaveData
    {
        public List<StageMissionProgressData> stages = new List<StageMissionProgressData>();
    }
    
    [CreateAssetMenu(fileName = "Stage progress save data", menuName = "SO/Mission/StageProgressSaveData", order = 0)]
    public class StageProgressSaveDataSO : SaveableSO<StageMissionProgressWrapperData>
    {
        private Dictionary<string, HashSet<MissionProgressData>> _stageMissionPairs = new Dictionary<string, HashSet<MissionProgressData>>();

        public override void LoadFile()
        {
            base.LoadFile();

            _stageMissionPairs = data.stages.ToDictionary(progressData => progressData.stageId,
                progressData => progressData.missions.ToHashSet());
        }

        public bool IsMissionCompleted(string stageId, string missionId)
        {
            if (string.IsNullOrEmpty(stageId) || string.IsNullOrEmpty(missionId))
                return false;

            StageMissionProgressData stageProgress = data.stages
                .FirstOrDefault(stage => stage.stageId == stageId);

            return stageProgress != null && stageProgress.missions.Any(mission =>
                mission.missionId == missionId && mission.isCompleted);
        }

        public void SaveMissionCompleted(string stageId, string missionId)
        {
            if (string.IsNullOrEmpty(stageId) || string.IsNullOrEmpty(missionId)) return;

            StageMissionProgressData stageProgress = data.stages
                .FirstOrDefault(stage => stage.stageId == stageId);

            if (stageProgress == null)
            {
                stageProgress = new StageMissionProgressData { stageId = stageId };
                data.stages.Add(stageProgress);
            }

            MissionProgressData missionProgress = stageProgress.missions
                .FirstOrDefault(mission => mission.missionId == missionId);

            if (missionProgress == null)
            {
                missionProgress = new MissionProgressData { missionId = missionId };
                stageProgress.missions.Add(missionProgress);
            }

            missionProgress.isCompleted = true;
        }

        public override bool Execute()
        {
            data.stages.Clear();
            return data.stages.Count == 0;
        }

        public HashSet<MissionProgressData> GetMissionProgressData(string stageId) => _stageMissionPairs.GetValueOrDefault(stageId);
    }
}
