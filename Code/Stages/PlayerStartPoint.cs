using EventSystem;
using UnityEngine;

namespace Code.Stages
{
    public class PlayerStartPoint : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO stageChannel;
        [Space]
        [SerializeField] private Transform playerStartPointTrm;
        
        public Vector3 PlayerStartPointPos => playerStartPointTrm.position;
        
        private void Awake()
        {
            //stageChannel.RaiseEvent(StageEvents.ActiveStageEvent.Initializer(PlayerStartPointPos));
        }
    }
}