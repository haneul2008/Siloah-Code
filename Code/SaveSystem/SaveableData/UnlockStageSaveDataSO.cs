using System;
using System.Collections.Generic;
using Code.Stages;
using UnityEngine;

namespace Code.SaveSystem.SaveableData
{
    [Serializable]
    public class UnlockStageInfo
    {
        public string stageData;
        public string stageName;
        public bool isUnlocked;

        public UnlockStageInfo(string data, string name, bool unlocked)
        {
            stageData = data;
            stageName = name;
            isUnlocked = unlocked;
        }
    }
    
    [Serializable]
    public class UnlockStageInfoWrapperData : SaveData
    {
        public string lastStageDataID;
        public List<UnlockStageInfo> unlockInfoList = new List<UnlockStageInfo>();
    }
    
    [CreateAssetMenu(fileName = "UnlockStageSaveData", menuName = "SO/SaveSystem/UnlockStage", order = 0)]
    public class UnlockStageSaveDataSO : SaveableSO<UnlockStageInfoWrapperData>
    {
        public override bool Execute()
        {
            data.unlockInfoList.Clear();
            data.lastStageDataID = string.Empty;
            return string.IsNullOrEmpty(data.lastStageDataID) && data.unlockInfoList.Count == 0;
        }
    }
}