using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Stages;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.Models
{
    public enum MapUIProperty
    {
        ActiveStages,
        FocusedStage,
        FocusedArea,
        LastStage
    }

    public class MapModel : ModelBase
    {
        [SerializeField] private GameEventChannelSO stageChannel;
        [Inject] private StageActiveManagerSO stageActiveManager;

        #region Properties

        public List<StageDataSO> ActiveStages
        {
            get => GetProperty<List<StageDataSO>>(MapUIProperty.ActiveStages);
            set => SetProperty(MapUIProperty.ActiveStages, value);
        }

        public StageDataSO FocusedStage
        {
            get => GetProperty<StageDataSO>(MapUIProperty.FocusedStage);
            set => SetProperty(MapUIProperty.FocusedStage, value);
        }

        public StageDataSO LastStage
        {
            get => GetProperty<StageDataSO>(MapUIProperty.LastStage);
            set => SetProperty(MapUIProperty.LastStage, value);
        }

        #endregion

        protected override async void Initialize()
        {
            base.Initialize();
            ActiveStages = new List<StageDataSO>();
            FocusedStage = null;
            LastStage = null;

            await UniTask.WaitForEndOfFrame();

            ActiveStages = stageActiveManager.ActiveStageDataList;
            LastStage = stageActiveManager.LastStageData;
            stageChannel.AddListener<ActiveStageEvent>(HandleStageActive);
        }

        private void HandleStageActive(ActiveStageEvent obj)
        {
            MutateProperty(MapUIProperty.ActiveStages, (List<StageDataSO> list) => list.Add(obj.stageData));
        }

        public void MoveStage(StageDataSO data)
        {
            stageActiveManager.MoveScene(data);
        }
    }
}