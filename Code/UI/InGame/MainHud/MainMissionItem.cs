using Code.Missions;
using Code.Missions.MissionLogics;
using Code.UI.InGame.Models;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class MainMissionItem : MissionItem
    {
        private string _missionString;
        private bool _isMissionSuccess;

        public override void SetMission(MissionViewData view)
        {
            base.SetMission(view);
            if(view.Mission == null) return;
            _missionString = view.ObjectiveDescription;
        }

        public void SetMissionProgress(string desc)
        {
            if (!_isMissionSuccess)
                missionText.text = desc;
        }

        protected override void SetSuccessIndicator(MissionState? state)
        {
            base.SetSuccessIndicator(state);
            _isMissionSuccess = state == MissionState.Success;
            if (_isMissionSuccess)
            {
                missionText.text = _missionString;
            }
        }
    }
}