using Code.Missions;
using Code.Missions.MissionLogics;
using Code.UI.InGame.Models;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Code.UI.InGame
{
    public abstract class MissionItem : ViewBase
    {
        [SerializeField] protected UIViewElement element;
        [SerializeField] protected TextMeshProUGUI missionText;
        [SerializeField] protected GameObject successIndicator;

        public MissionViewData MissionView { get; private set; }
        public MissionState? CurrentState { get; private set; }

        private void Awake()
        {
            Initialize();
            LocalizationSettings.SelectedLocaleChanged += HandleSelectedLocaleChanged;
        }

        private void OnDestroy()
        {
            LocalizationSettings.SelectedLocaleChanged -= HandleSelectedLocaleChanged;
        }

        private void HandleSelectedLocaleChanged(Locale _)
        {
            if (MissionView.Mission == null)
                return;

            MissionDataSO mission = MissionView.Mission;
            MissionLogic logic = mission.GetInstance();
            string objective = logic != null
                ? mission.GetObjectiveDescription(logic)
                : MissionView.ObjectiveDescription;

            SetMission(new MissionViewData(
                mission,
                MissionView.State,
                objective,
                MissionView.ProgressDescription,
                MissionView.PlayEffect));
            SetMissionState(MissionView.State);
        }

        public virtual void SetMission(MissionViewData view)
        {
            MissionView = view;
            SetMissionState(null);
            if (MissionView.Mission == null)
            {
                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);
            missionText.text = view.ObjectiveDescription;
        }

        public void SetMissionState(MissionState? state, bool playEffect = false)
        {
            CurrentState = state;

            if (element == null)
            {
                SetSuccessIndicator(state);
                return;
            }

            if (state == MissionState.Success)
                element.AddState(UIStringKeys.SuccessKey).Forget();
            else
                element.RemoveState(UIStringKeys.SuccessKey).Forget();

            SetSuccessIndicator(state);

            if (playEffect && state.HasValue)
                element.EffectState(UIStringKeys.EffectKey).Forget();
        }

        protected virtual void SetSuccessIndicator(MissionState? state)
        {
            if (successIndicator != null)
                successIndicator.SetActive(state == MissionState.Success);
        }
    }
}
