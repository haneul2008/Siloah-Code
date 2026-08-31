using Code.Core.EventSystem;
using Code.Entities;
using Code.Missions;
using EventSystem;
using GondrLib.Dependencies;
using UnityEngine;

namespace Code.Stages
{
    [DefaultExecutionOrder(-10), Provide]
    public class StageManager : MonoBehaviour, IDependencyProvider
    {
        [Header("Data")]
        [SerializeField] private GameEventChannelSO stageChannel;
        [SerializeField] private GameEventChannelSO saveDataChannel;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO missionChannel;
        [Space]
        [SerializeField] private StageActiveManagerSO stageActiveManager;
        [SerializeField] private EntityFinderSO playerFinder;

        [Header("Value")] 
        [SerializeField] private bool enableWaypointStart;

        private void Awake()
        {
            stageActiveManager.Initialize();
            stageChannel.AddListener<ActiveStageEvent>(HandleActiveStage);
        }

        private void Start()
        {
            //꼭 Awake 이후에 해줄 것
            saveDataChannel.RaiseEvent(SaveDataEvents.GameLoadDataEvent);
            stageActiveManager.ActiveCurrentSceneMissions();
            
            uiChannel.RaiseEvent(UIEvents.UIFadeStartEvent.Initializer(true));
        }

        private void OnDestroy()
        {
            stageActiveManager.UnInitialize();
            stageChannel.RemoveListener<ActiveStageEvent>(HandleActiveStage);
        }

        private void HandleActiveStage(ActiveStageEvent evt)
        {
            if (enableWaypointStart)
            {
                //playerFinder.Target.transform.position = evt.playerStartPos;
            }
        }

        public void OnActiveStage(StageDataSO stageData, bool isActive = true)
        {
            stageActiveManager.OnActiveStage(stageData, isActive);
        }
        
        public void OnActiveStage(StageDataSO[] stageDataArray, bool isActive = true)
        {
            stageActiveManager.OnActiveStage(stageDataArray, isActive);
        }
        
        public void RemoveStage(StageDataSO stageData)
        {
            stageActiveManager.RemoveStage(stageData);
        }
        
        public void MoveScene(StageDataSO stageData)
        {
            missionChannel.RaiseEvent(MissionEvents.MissionResultRequestEvent);
            
            saveDataChannel.RaiseEvent(SaveDataEvents.GameSaveDataEvent);
            stageActiveManager.MoveScene(stageData);
        }
    }
}
