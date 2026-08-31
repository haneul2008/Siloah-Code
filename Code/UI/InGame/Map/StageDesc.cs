using System;
using Code.Stages;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;

namespace Code.UI.InGame.Map
{
    public class StageDesc : ItemDesc<StageDataSO>, IUIBindable
    {
        [SerializeField] private MapMissionListPresenter missionList;

        public Enum BindKey => MapUIProperty.FocusedStage;

        public void Bind(object v)
        {
            if (v is not StageDataSO data)
            {
                SetInfo(null);
                missionList?.SetStageData(null);
                return;
            }

            SetInfo(data);
            missionList?.SetStageData(data);
        }

        public void Initialize()
        {
        }
    }
}
