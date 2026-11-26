using System;
using UnityEngine;

namespace Code.SaveSystem.SaveableData
{
    [Serializable]
    public class ScarecrowGateSaveData : SaveData
    {
        public bool isCleared;
        public Quaternion leftDoorLocalRotation = Quaternion.identity;
        public Quaternion rightDoorLocalRotation = Quaternion.identity;
    }

    [CreateAssetMenu(fileName = "ScarecrowGateSaveData", menuName = "SO/SaveSystem/ScarecrowGate")]
    public class ScarecrowGateSaveDataSO : SaveableSO<ScarecrowGateSaveData>
    {
        public override void LoadFile()
        {
            // A deleted save must not reuse progress retained by the ScriptableObject.
            ResetProgress();
            base.LoadFile();
        }

        public void SaveCleared(Quaternion leftDoorRotation, Quaternion rightDoorRotation)
        {
            data.isCleared = true;
            data.leftDoorLocalRotation = leftDoorRotation;
            data.rightDoorLocalRotation = rightDoorRotation;
            SaveFile();
        }

        public override bool Execute()
        {
            ResetProgress();
            return !data.isCleared;
        }

        private void ResetProgress()
        {
            data.isCleared = false;
            data.leftDoorLocalRotation = Quaternion.identity;
            data.rightDoorLocalRotation = Quaternion.identity;
        }
    }
}
