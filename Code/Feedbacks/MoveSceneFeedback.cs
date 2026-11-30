using DependencyInjection.Runtime;
using Code.Stages;
using DG.Tweening;
using UnityEngine;

namespace Feedbacks
{
    public class MoveSceneFeedback : Feedback
    {
        [Inject] private StageActiveManagerSO stageActiveM;
        [SerializeField] private StageDataSO moveStageData;
        [SerializeField] private float moveDelayTime;
        
        public override void PlayFeedback()
        {
            DOVirtual.DelayedCall(moveDelayTime, () => stageActiveM.MoveScene(moveStageData), false);
        }

        public override void StopFeedback()
        {
            
        }
    }
}