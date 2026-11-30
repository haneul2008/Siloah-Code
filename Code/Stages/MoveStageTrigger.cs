using Code.Extensions;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Stages
{
    public class MoveStageTrigger : MonoBehaviour
    {
        [SerializeField] private StageDataSO moveStageData;
        [SerializeField] private StageDataSO[] activeStageData;
        [SerializeField] private GameEventChannelSO stageChannel;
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
            stageChannel.RaiseEvent(StageEvents.StageClearEvent);
            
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
