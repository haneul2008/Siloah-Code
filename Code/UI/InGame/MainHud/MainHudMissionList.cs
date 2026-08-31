using System.Collections.Generic;
using System.Linq;
using Code.Missions;
using Code.UI;
using Code.UI.InGame.Models;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    [DisallowMultipleComponent]
    public class MainHudMissionList : ViewBase
    {
        [Header("Data")] [SerializeField] private GameObject missionItemPrefab;

        [Header("UI")] [SerializeField] private Transform itemRoot;
        [SerializeField] private UIViewElement element;

        private readonly Dictionary<MissionDataSO, MainMissionItem> _missionItems =
            new Dictionary<MissionDataSO, MainMissionItem>();


        private void Awake()
        {
            Initialize();

            if (itemRoot == null)
                itemRoot = transform;

            if (element == null)
                element = GetComponent<UIViewElement>();

            element.RemoveState(UIStringKeys.ShowKey).Forget();
        }

        public void SetMissions(IEnumerable<MissionViewData> missions)
        {
            if (missions == null)
            {
                ClearMissions();
                return;
            }

            Dictionary<MissionDataSO, MissionViewData> missionList = missions.ToDictionary(x => x.Mission);
            // Debug.Log($"missions coutn  ; {missionList.Count()}");
            if (missionList.Count == 0)
            {
                ClearMissions();
                return;
            }

            var activeMissions = new HashSet<MissionDataSO>();
            foreach (var mission in missionList)
            {
                SyncMission(mission.Value);
                activeMissions.Add(mission.Key);
            }

            foreach (KeyValuePair<MissionDataSO, MainMissionItem> pair in _missionItems)
            {
                if (pair.Key == null || activeMissions.Contains(pair.Key))
                    continue;

                pair.Value?.SetMission(missionList[pair.Key]);
            }

            UpdateVisibility();
        }

        public void SyncMission(MissionViewData missionData)
        {
            if (missionData.Mission == null)
            {
                UpdateVisibility();
                return;
            }

            var missionItem = GetOrCreateMissionItem(missionData);
            if (missionItem == null)
            {
                UpdateVisibility();
                return;
            }

            ApplyMissionState(missionData, missionItem);
            UpdateVisibility();
        }

        private MainMissionItem GetOrCreateMissionItem(MissionViewData mission)
        {
            if (_missionItems.TryGetValue(mission.Mission, out var missionItem) && missionItem != null)
            {
                missionItem.gameObject.SetActive(true);
                return missionItem;
            }

            if (missionItemPrefab == null)
            {
                Debug.LogError($"{nameof(MainHudMissionList)} requires a mission item prefab.", this);
                return null;
            }

            Transform root = itemRoot != null ? itemRoot : transform;
            GameObject instance = Instantiate(missionItemPrefab, root);
            missionItem = instance.GetComponent<MainMissionItem>();

            if (missionItem == null)
            {
                Debug.LogError(
                    $"{nameof(MainHudMissionList)} missionItemPrefab must contain {nameof(MainMissionItem)}.",
                    instance);
                Destroy(instance);
                return null;
            }

            missionItem.SetMission(mission);
            _missionItems[mission.Mission] = missionItem;

            if (element != null)
                element.EffectState(UIStringKeys.EffectKey).Forget();

            return missionItem;
        }

        private void ApplyMissionState(MissionViewData missionData, MainMissionItem missionItem)
        {
            if (missionData.Mission == null)
            {
                missionItem.SetMissionState(MissionState.Running);
                return;
            }

            MissionState? state = missionData.State ?? MissionState.Running;
            missionItem.SetMissionState(state ?? MissionState.Running, missionData.PlayEffect);

            if (string.IsNullOrEmpty(missionData.ProgressDescription) == false)
                missionItem.SetMissionProgress(missionData.ProgressDescription);
        }

        private void UpdateVisibility()
        {
            if (element == null)
                return;

            bool hasAnyMission = false;
            foreach (var missionItem in _missionItems.Values)
            {
                if (missionItem != null && missionItem.MissionView.Mission != null&& missionItem.gameObject.activeSelf)
                {
                    hasAnyMission = true;
                    break;
                }

                // Debug.Log($"Is mission item not null ? {missionItem != null}\n" +
                //           $"Is mission in mission itme not null ? {missionItem.MissionView.Mission != null}\n" +
                //           $"Is mission game object active ? {missionItem.gameObject.activeSelf}");
            }

            // Debug.Log($"Has any mission ?? :{hasAnyMission}");
            if (hasAnyMission)
                element.AddState(UIStringKeys.ShowKey).Forget();
            else
                element.RemoveState(UIStringKeys.ShowKey).Forget();
        }

        private void ClearMissions()
        {
            foreach (KeyValuePair<MissionDataSO, MainMissionItem> pair in _missionItems)
                pair.Value?.SetMission(default);

            UpdateVisibility();
        }
    }
}