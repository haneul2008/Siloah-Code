using System.Collections.Generic;
using Code.UI.InGame.Models;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame
{
    public abstract class MissionList<TMissionItem> : ViewBase where TMissionItem : MissionItem
    {
        [SerializeField] protected UIViewElement element;
        [SerializeField] protected GameObject missionPrefab;

        protected readonly List<TMissionItem> _missionItems = new List<TMissionItem>();
        protected RectTransform _rectTransform;

        private void Awake()
        {
            Initialize();
            _rectTransform = transform as RectTransform;
        }

        public async UniTask SetMissions(List<MissionViewData> missions, bool keepHiddenUntilIntro = false)
        {
            if (missions == null || missions.Count == 0)
            {
                await SetEmpty();
                return;
            }

            for (int i = 0; i < missions.Count; i++)
            {
                if (_missionItems.Count <= i)
                {
                    var newMission = Instantiate(missionPrefab, transform).GetComponent<TMissionItem>();
                    _missionItems.Add(newMission);
                }

                _missionItems[i].gameObject.SetActive(true);
                _missionItems[i].SetMission(missions[i]);
                _missionItems[i].SetMissionState(missions[i].State);
            }

            for (int i = missions.Count; i < _missionItems.Count; i++)
                _missionItems[i].SetMission(default);

            RefreshLayout();

            if (element != null)
            {
                if (keepHiddenUntilIntro)
                    await element.RemoveState(UIStringKeys.ShowKey, true);
                else
                    await element.AddState(UIStringKeys.ShowKey, 1, true);
            }
        }

        public void HandleMissionStateChanged(MissionViewData missionData)
        {
            if (missionData.Mission == null)
                return;

            foreach (TMissionItem item in _missionItems)
            {
                if (item == null || item.MissionView.Mission != missionData.Mission)
                    continue;

                item.SetMissionState(missionData.State, missionData.PlayEffect);
            }
        }

        private void RefreshLayout()
        {
            if (_rectTransform == null)
                _rectTransform = transform as RectTransform;

            if (_rectTransform == null)
                return;

            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_rectTransform);
        }

        private async UniTask SetEmpty()
        {
            if (element != null)
                await element.RemoveState(UIStringKeys.ShowKey, true);

            foreach (var item in _missionItems)
                item.SetMission(default);

            RefreshLayout();
        }
    }
}
