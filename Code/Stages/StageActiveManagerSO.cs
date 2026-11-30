using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.EventSystem;
using Code.Missions;
using Code.SaveSystem;
using Code.SaveSystem.SaveableData;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.Stages
{
    [CreateAssetMenu(fileName = "StageActiveManagerSO", menuName = "SO/Stage/StageActiveManagerSO", order = 0)]
    [Provide(typeof(StageActiveManagerSO))]
    public class StageActiveManagerSO : ScriptableObject
    {
        [Inject] private SaveManager _saveManager;

        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO stageChannel;
        [SerializeField] private GameEventChannelSO missionChannel;
        [SerializeField] private SaveableSO<UnlockStageInfoWrapperData> unlockStageSaveData;
        
        [SerializeField] private List<StageDataSO> stageDataList;
        [field:SerializeField] public List<StageDataSO> ActiveStageDataList { get; private set; }
        [field: SerializeField] public StageDataSO LastStageData { get; private set; }
        
        public StageDataSO CurrentStage { get; private set; }

        private Dictionary<StageDataSO, bool> _stageActiveDict;
        

        public void Initialize()
        {
            unlockStageSaveData.OnDataSave += HandleUnlockStageSave;
            unlockStageSaveData.OnDataLoaded += HandleUnlockStageLoaded;
            
            if(_stageActiveDict != null)
                return;
            
            _stageActiveDict = new Dictionary<StageDataSO, bool>();
            
            foreach (var stage in stageDataList)
            {
                if (stage != null)
                {
                    _stageActiveDict.TryAdd(stage, false);
#if UNITY_EDITOR
                    if (ActiveStageDataList.Contains(stage) == false && stage.isActive)
                    {
                        ActiveStageDataList.Add(stage);
                    }
#endif
                }
            }

            foreach (var activeStage in ActiveStageDataList)
            {
                _stageActiveDict[activeStage] = true;
            }
            
            //현재 실행되는 씬으로 변경. 실행 시 한 번만 적용.
            string currentSceneName = SceneManager.GetActiveScene().name;
            
            foreach (var stageData in stageDataList)
            {
                if (stageData.isStage && stageData.sceneName.ToString() == currentSceneName)
                {
                    LastStageData = stageData;
                    unlockStageSaveData.SaveFile();
                    break;
                }
            }
        }
        
        public void UnInitialize()
        {
            unlockStageSaveData.OnDataSave -= HandleUnlockStageSave;
            unlockStageSaveData.OnDataLoaded -= HandleUnlockStageLoaded;
        }

        public void OnActiveStage(StageDataSO stageData, bool isActive = true)
        {
            if (_stageActiveDict.ContainsKey(stageData))
            {
                _stageActiveDict[stageData] = isActive;

                if (ActiveStageDataList.Contains(stageData) == false)
                {
                    ActiveStageDataList.Add(stageData);
                }
                
                stageChannel.RaiseEvent(StageEvents.ActiveStageEvent.Initializer(stageData));
            }
            else
            {
                //Debug.LogError($"StageActiveManagerSO: Can't register stage {stageData}");
            }
        }
        
        public void OnActiveStage(StageDataSO[] stageDataArray, bool isActive = true)
        {
            foreach (var stageData in stageDataArray)
            {
                if (_stageActiveDict.ContainsKey(stageData))
                {
                    _stageActiveDict[stageData] = isActive;
                    
                    if (ActiveStageDataList.Contains(stageData) == false)
                    {
                        ActiveStageDataList.Add(stageData);
                    }
                    
                    stageChannel.RaiseEvent(StageEvents.ActiveStageEvent.Initializer(stageData));
                }
                else
                {
                    //Debug.LogError($"StageActiveManagerSO: Can't register stage {stageData}");
                }
            }
        }
        
        public void RemoveStage(StageDataSO stageData)
        {
            _stageActiveDict.Remove(stageData);
            ActiveStageDataList.Remove(stageData);
        }
        
        public void MoveScene(StageDataSO stageData, Action onComplete = null)
        {
            if (_stageActiveDict.ContainsKey(stageData))
            {
                uiChannel.RaiseEvent(UIEvents.UIFadeStartAsyncEvent.Initializer(true,
                    progress => SceneLoadAsync(stageData, progress, onComplete)));
            }
        }

        public void ActiveCurrentSceneMissions()
        {
            string currentSceneName = SceneManager.GetActiveScene().name;
            StageDataSO currentStage = stageDataList.FirstOrDefault(stageData =>
                stageData != null &&
                stageData.isStage &&
                stageData.sceneName.ToString() == currentSceneName);
            
            CurrentStage = currentStage;

            if (currentStage == null)
                return;

            LastStageData = currentStage;
            ActiveMissions(currentStage);
        }

        private void ActiveMissions(StageDataSO stageData)
        {
            foreach (MissionDataSO mission in stageData.missions)
                missionChannel.RaiseEvent(MissionEvents.MissionActiveEvent.Initializer(stageData, mission));
        }

        private async UniTask SceneLoadAsync(StageDataSO stageData, IProgress<float> progress, Action onComplete = null)
        {
            if (stageData.isStage)
            {
                LastStageData = stageData;
                unlockStageSaveData.SaveFile();
            }

            progress?.Report(0f);

            AsyncOperation operation = SceneManager.LoadSceneAsync(stageData.sceneName.ToString());

            while (operation is { isDone: false })
            {
                progress?.Report(Mathf.Clamp01(operation.progress / 0.9f));
                await UniTask.Yield();
            }

            progress?.Report(1f);

            onComplete?.Invoke();
        }

        private void HandleUnlockStageSave()
        {
            List<UnlockStageInfo> infoList = _stageActiveDict
                .Select(pair => new UnlockStageInfo(pair.Key?.ID, 
                    string.IsNullOrEmpty(pair.Key?.DisplayName) ? pair.Key?.name : pair.Key.DisplayName, 
                    pair.Value))
                .ToList();
            
            unlockStageSaveData.data.unlockInfoList = infoList;
            unlockStageSaveData.data.lastStageDataID = LastStageData?.ID;
        }
        
        private void HandleUnlockStageLoaded(UnlockStageInfoWrapperData data)
        {
            foreach (var info in data.unlockInfoList)
            {
                StageDataSO stageData = _saveManager.GetAsset<StageDataSO>(info.stageData);
                if (_stageActiveDict.ContainsKey(stageData))
                {
                    _stageActiveDict[stageData] = info.isUnlocked;
                }
            }

            ActiveStageDataList.Clear();
            
            foreach (var stageActive in _stageActiveDict)
            {
                if (stageActive.Value == false)
                    continue;

                ActiveStageDataList.Add(stageActive.Key);
            }

            StageDataSO lastStageData = _saveManager.GetAsset<StageDataSO>(data.lastStageDataID);
            
            if (lastStageData != null && lastStageData.isStage)
            {
                LastStageData = lastStageData;
            }
        }

        public void SetLastStageData(StageDataSO stageData)
        {
            LastStageData = stageData;
        }
    }
}
