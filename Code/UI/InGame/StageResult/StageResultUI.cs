using System.Collections.Generic;
using Code.Stages;
using Code.UI.InGame.Models;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using Input;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.StageResult
{
    public class StageResultUI : ViewBase
    {
        [Header("UI")] [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement rootElement;
        [SerializeField] private UIViewElement stageNameElement;
        [SerializeField] private UIViewElement continueButtonElement;
        [SerializeField] private TextMeshProUGUI stageNameText;
        [SerializeField] private ResultMissionList missionList;
        [SerializeField] private RewardList rewardList;
        [SerializeField] private UIInputSO uiInput;

        [Header("Flow")] [SerializeField] private bool pauseGameWhileShowing = true;
        [SerializeField] private float noMissionAutoSkipDelay = 2f;

        private List<MissionViewData> _missions = new List<MissionViewData>();
        private List<string> _rewards = new List<string>();
        private bool _isShowing;
        private float _previousTimeScale = 1f;
        private UniTaskCompletionSource _submitSource;
        private StageDataSO _currentStageData;

        private void Awake()
        {
            if (canvas != null)
                canvas.enabled = false;

            missionList?.Initialize();
            rewardList?.Initialize();

            if (rewardList != null)
                rewardList.OnRewardShown += HandleRewardShown;

            if (rootElement != null)
                rootElement.RemoveState(UIStringKeys.ShowKey).Forget();
        }

        public StageDataSO CurrentStageData => _currentStageData;

        public void SetStageData(StageDataSO stageData)
        {
            _currentStageData = stageData;
        }

        public void SetMissions(List<MissionViewData> missions)
        {
            _missions = missions ?? new List<MissionViewData>();
        }

        public void SetRewards(List<string> rewards)
        {
            _rewards = rewards ?? new List<string>();
            HandleRewardsChanged(_rewards);
        }

        private void OnDestroy()
        {
            if (uiInput != null)
                uiInput.OnSubmitPressed -= HandleSubmitPressed;
        }

        public async UniTask<bool> PlayPresentation()
        {
            StageDataSO clearedStage = _currentStageData;
            if (_isShowing || clearedStage == null)
                return false;

            _isShowing = true;
            _submitSource = new UniTaskCompletionSource();

            if (pauseGameWhileShowing)
            {
                _previousTimeScale = Time.timeScale;
                Time.timeScale = 0f;
            }

            if (stageNameText != null)
            {
                stageNameText.text = string.IsNullOrWhiteSpace(clearedStage.DisplayName)
                    ? clearedStage.sceneName.ToString()
                    : clearedStage.DisplayName;
            }

            HandleRewardsChanged(_rewards);

            try
            {
                if (canvas != null)
                    canvas.enabled = true;

                if (rootElement != null)
                    await rootElement.AddState(UIStringKeys.ShowKey, 10, true);

                await stageNameElement.AddState(UIStringKeys.ShowKey, 10, true);

                if (missionList != null)
                {
                    await missionList.SetMissions(_missions, true);
                    await missionList.PlayResult();
                }

                if (rewardList != null)
                    await rewardList.ShowRewards();

                continueButtonElement.AddState(UIStringKeys.ShowKey, 10, true).Forget();

                if (uiInput != null)
                {
                    uiInput.OnSubmitPressed -= HandleSubmitPressed;
                    uiInput.OnSubmitPressed += HandleSubmitPressed;
                    uiInput.SetEnabled(true);
                }

                if (_missions.Count > 0)
                {
                    await _submitSource.Task;
                }
                else if (noMissionAutoSkipDelay > 0f)
                {
                    await UniTask.WaitForSeconds(noMissionAutoSkipDelay, true);
                }

                if (uiInput != null)
                {
                    uiInput.OnSubmitPressed -= HandleSubmitPressed;
                    uiInput.SetEnabled(false);
                }

                if (rootElement != null)
                    await rootElement.RemoveState(UIStringKeys.ShowKey);
            }
            finally
            {
                if (uiInput != null)
                {
                    uiInput.OnSubmitPressed -= HandleSubmitPressed;
                    uiInput.SetEnabled(false);
                }

                if (canvas != null)
                    canvas.enabled = false;

                if (pauseGameWhileShowing)
                    Time.timeScale = _previousTimeScale;

                _submitSource = null;
                _isShowing = false;
            }

            return true;
        }

        private void HandleSubmitPressed()
        {
            if (_isShowing == false)
                return;

            _submitSource?.TrySetResult();
        }

        private void HandleRewardsChanged(IReadOnlyList<string> rewards)
        {
            if (rewardList == null)
                return;

            rewardList.SetRewards(rewards);
        }
        
        private void HandleRewardShown()
        {
            rootElement.PlayEffect(UIStringKeys.EffectKey, true).Forget();
        }
    }
}
