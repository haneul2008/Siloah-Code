using System;
using System.Collections.Generic;
using Code.Souls.Core;
using UnityEngine;

namespace Code.SaveSystem.SaveableData
{
    [Serializable]
    public class RemainManaInfo
    {
        public SoulType soulType;
        public int amount;

        public RemainManaInfo(SoulType type, int count)
        {
            soulType = type;
            amount = count;
        }
    }
    
    [Serializable]
    public class RemainManaInfoWrapperData : SaveData
    {
        public List<RemainManaInfo> remainManaInfos = new List<RemainManaInfo>();
    }
    
    [CreateAssetMenu(fileName = "RemainManaSaveData", menuName = "SO/SaveSystem/RemainMana", order = 0)]
    public class RemainManaSaveDataSO :  SaveableSO<RemainManaInfoWrapperData>
    {
        public override bool Execute()
        {
            data.remainManaInfos.Clear();
            return data.remainManaInfos.Count == 0;
        }
    }
}