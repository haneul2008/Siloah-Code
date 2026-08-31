using System;
using System.Collections.Generic;
using Code.Utility.PreBuilds;
using UnityEngine;

namespace Code.SaveSystem.SaveableData
{
    [Serializable]
    public class UnlockSoulInfo
    {
        public string soulData;
        public bool isUnlocked;

        public UnlockSoulInfo(string data, bool unlocked)
        {
            soulData = data;
            isUnlocked = unlocked;
        }
    }
    
    [Serializable]
    public class UnlockSoulInfoWrapperData : SaveData
    {
        public List<UnlockSoulInfo> unlockInfoList = new List<UnlockSoulInfo>();
    }
    
    [CreateAssetMenu(fileName = "AcquiredSoulSaveData", menuName = "SO/SaveSystem/AcquiredSoul")]
    public class AcquiredSoulSaveDataSO : SaveableSO<UnlockSoulInfoWrapperData>
    {
        public override bool Execute()
        {
            data.unlockInfoList.Clear();
            return data.unlockInfoList.Count == 0;
        }
    }
}