using Code.Missions;
using Code.Missions.MissionLogics;
using Code.UI;
using Code.UI.InGame.Models;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class MissionItem : ViewBase
    {
        
        [SerializeField] protected UIViewElement element;
        [SerializeField] protected TextMeshProUGUI missionText;
        [SerializeField] protected GameObject successIndicator;

        public MissionViewData MissionView { get; private set; }
        public MissionState? CurrentState { get; private set; }

        private void Awake()
        {
            Initialize();

            if (successIndicator == null)
            {
                Transform checkMark = transform.Find("CheckMark");
                if (checkMark != null)
                    successIndicator = checkMark.gameObject;
            }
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
            Debug.Log($"Mission Text : {view.ObjectiveDescription}");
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

            if (string.IsNullOrEmpty(UIStringKeys.SuccessKey) == false)
            {
                if (state == MissionState.Success)
                    element.AddState(UIStringKeys.SuccessKey).Forget();
                else
                    element.RemoveState(UIStringKeys.SuccessKey).Forget();
            }

            SetSuccessIndicator(state);

            if (playEffect && state.HasValue)
                element.EffectState(UIStringKeys.EffectKey).Forget();
        }

        public void PrepareIntro()
        {
            if (MissionView.Mission == null || element == null)
                return;

            element.AddState(UIStringKeys.HideKey).Forget();
        }

        public async UniTask PlayIntro()
        {
            if (MissionView.Mission == null)
                return;

            gameObject.SetActive(true);

            if (element == null)
                return;

            await element.RemoveState(UIStringKeys.HideKey, true);
            await element.EffectState(UIStringKeys.EffectKey);
        }

        protected virtual void SetSuccessIndicator(MissionState? state)
        {
            if (successIndicator != null)
                successIndicator.SetActive(state == MissionState.Success);
        }
    }
}