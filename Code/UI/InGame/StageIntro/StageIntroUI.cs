using System.Collections.Generic;
using Code.Stages;
using Code.UI;
using Code.UI.InGame.Map;
using Code.UI.InGame.Models;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.StageIntro
{
    public class StageIntroUI : ViewBase
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement rootElement;
        [SerializeField] private TextMeshProUGUI stageNameText;
        [SerializeField] private IntroMissionList missionList;
        [SerializeField] private float stageNameDuration = 1.2f;
        [SerializeField] private float holdDuration = 1.25f;
        [SerializeField] private bool pauseGame = true;

        private List<MissionViewData> _missions = new List<MissionViewData>();
        private StageDataSO _currentStageData;

        private void Awake()
        {
            Initialize();
            if (canvas != null)
                canvas.enabled = false;

            missionList?.Initialize();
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

        public async UniTask PlayPresentation()
        {
            StageDataSO stageData = _currentStageData;

            if (stageData == null || canvas == null || rootElement == null)
                return;

            float previousTimeScale = Time.timeScale;
            try
            {
                if (pauseGame)
                    Time.timeScale = 0f;

                if (stageNameText != null)
                {
                    string stageName = string.IsNullOrWhiteSpace(stageData.DisplayName)
                        ? stageData.sceneName.ToString()
                        : stageData.DisplayName;
                    stageNameText.text = stageName;
                }

                canvas.enabled = true;

                await UniTask.NextFrame();
                await rootElement.AddState(UIStringKeys.ShowKey, 10, true);

                if (stageNameDuration > 0f)
                    await UniTask.WaitForSeconds(stageNameDuration, true);

                if (missionList != null)
                {
                    await missionList.SetMissions(_missions, true);

                    if (_missions.Count > 0)
                    {
                        bool lastTextEffectCompleted = await missionList.PlayIntro();
                        if (!lastTextEffectCompleted)
                            await rootElement.RemoveState(UIStringKeys.ShowKey, true);
                    }
                }

                if (holdDuration > 0f &&
                    (missionList == null || _missions.Count == 0 ||
                     rootElement.HasState(UIStringKeys.ShowKey)))
                    await UniTask.WaitForSeconds(holdDuration, true);

                await rootElement.RemoveState(UIStringKeys.ShowKey, true);
            }
            finally
            {
                if (canvas != null)
                    canvas.enabled = false;

                if (pauseGame)
                    Time.timeScale = previousTimeScale;
            }
        }
    }
}
