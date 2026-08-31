using System.Collections.Generic;
using Code.Missions;
using Code.UI.InGame.Models;
using Code.UI;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Map
{
    public class MapMissionList : ViewBase
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private GameObject missionPrefab;
        
        private readonly List<MapMissionItem> _missionItems = new List<MapMissionItem>();
        private RectTransform _rectTransform;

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

            Debug.Log($"Mission count : {missions.Count}");

            for (int i = 0; i < missions.Count; i++)
            {
                if (_missionItems.Count <= i)
                {
                    var newMission = Instantiate(missionPrefab, transform).GetComponent<MapMissionItem>();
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

        public async UniTask PlayIntro()
        {
            var activeItems = new List<MapMissionItem>();

            foreach (MapMissionItem item in _missionItems)
            {
                if (item == null || item.MissionView.Mission == null || item.gameObject.activeSelf == false)
                    continue;

                item.PrepareIntro();
                activeItems.Add(item);
            }

            if (element != null)
                await element.AddState(UIStringKeys.ShowKey, 1, true);

            var introTasks = new List<UniTask>(activeItems.Count);
            foreach (MapMissionItem item in activeItems)
                introTasks.Add(item.PlayIntro());

            await UniTask.WhenAll(introTasks);
        }

        private async UniTask SetEmpty()
        {
            if (element != null)
                await element.RemoveState(UIStringKeys.ShowKey, true);

            foreach (var item in _missionItems)
                item.SetMission(default);

            RefreshLayout();
        }

        public void HandleMissionStateChanged(MissionViewData missionData)
        {
            if (missionData.Mission == null)
                return;

            foreach (MapMissionItem item in _missionItems)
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
    }
}