using System;
using Code.Souls.Core;
using UnityEngine;

namespace Code.SaveSystem.SaveableData
{
    [Serializable]
    public class EquipSoulSaveData : SaveData
    {
        public SoulType inUseSoulType;
        public string devilData;
        public string godData;
    }

    [CreateAssetMenu(fileName = "EquipSoulSaveData", menuName = "SO/SaveSystem/EquipSoul")]
    public class EquipSoulSaveDataSO : SaveableSO<EquipSoulSaveData>
    {
        public override bool Execute()
        {
            data.inUseSoulType = SoulType.GOD;
            data.devilData = null;
            data.godData = null;

            return data.inUseSoulType == SoulType.GOD && data.devilData == null && data.godData == null;
        }
    }
}