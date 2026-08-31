using Code.Extensions;
using GondrLib.Dependencies;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Stages
{
    public class MoveStageTrigger : MonoBehaviour
    {
        public UnityEvent OnTriggerEnterEvent;

        [SerializeField] private StageDataSO moveStageData;
        [SerializeField] private StageDataSO[] activeStageData;
        [Space] [SerializeField] private LayerMask targetLayer;

        [Inject] private StageManager _stageManager;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.IsSameLayer(targetLayer))
            {
                MoveStage();
            }
        }

        public void MoveStage()
        {
            OnTriggerEnterEvent?.Invoke();
            Debug.Assert(moveStageData != null, "moveStageData가 없습니다.");

            if (activeStageData != null && activeStageData.Length > 0)
            {
                _stageManager.OnActiveStage(activeStageData);
            }

            _stageManager.MoveScene(moveStageData);

            Destroy(gameObject);
        }
    }
}
