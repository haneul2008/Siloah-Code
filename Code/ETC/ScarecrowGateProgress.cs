using Code.SaveSystem.SaveableData;
using UnityEngine;

namespace Code.ETC
{
    public class ScarecrowGateProgress : MonoBehaviour
    {
        [SerializeField] private ScarecrowGateSaveDataSO saveData;
        [SerializeField] private Scarecrow scarecrow;
        [SerializeField] private Transform leftDoor;
        [SerializeField] private Transform rightDoor;
        [SerializeField] private GameObject dialogueTrigger;

        private void OnEnable()
        {
            if (saveData != null)
                saveData.OnDataLoaded += RestoreProgress;
        }

        private void Start()
        {
            // StageManager loads all saves before the default-order Start callbacks.
            if (saveData != null)
                RestoreProgress(saveData.data);
        }

        private void OnDisable()
        {
            if (saveData != null)
                saveData.OnDataLoaded -= RestoreProgress;
        }

        // Called by the existing door-opening Timeline's completion signal.
        public void HandleOpenDoor()
        {
            if (saveData == null || saveData.data.isCleared || scarecrow == null || !scarecrow.IsDead)
                return;
            if (leftDoor == null || rightDoor == null)
                return;

            saveData.SaveCleared(leftDoor.localRotation, rightDoor.localRotation);
            scarecrow.HandleOpenDoor();
        }

        private void RestoreProgress(ScarecrowGateSaveData progress)
        {
            if (!progress.isCleared) return;

            if (leftDoor != null)
                leftDoor.localRotation = progress.leftDoorLocalRotation;
            if (rightDoor != null)
                rightDoor.localRotation = progress.rightDoorLocalRotation;

            // Restore without death events, dialogue, feedback, or replaying the Timeline.
            if (scarecrow != null)
            {
                scarecrow.IsDead = true;
                scarecrow.gameObject.SetActive(false);
            }

            if (dialogueTrigger != null)
                dialogueTrigger.SetActive(false);
        }
    }
}
