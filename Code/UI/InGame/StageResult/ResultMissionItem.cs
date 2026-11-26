using Code.Missions;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.StageResult
{
    public class ResultMissionItem : MissionItem
    {
        [SerializeField] private TextEffectHelper effect;
        
        public void PrepareResult()
        {
            if (MissionView.Mission == null || element == null)
                return;

            element.AddState(UIStringKeys.HideKey, 100).Forget();
            element.AddState(UIStringKeys.HideTextKey, 100).Forget();
        }

        public async UniTask PlayIntro()
        {
            if (MissionView.Mission == null)
                return;

            gameObject.SetActive(true);

            if (element == null)
                return;

            await element.RemoveState(UIStringKeys.HideKey, true);
            if (CurrentState == MissionState.Success) element.PlayEffect(UIStringKeys.SuccessKey).Forget();
            else element.PlayEffect(UIStringKeys.FailKey).Forget();
            element.RemoveState(UIStringKeys.HideTextKey, true).Forget();
            element.PlayEffect(UIStringKeys.ShowKey, true).Forget();
            await effect.RefreshTextEffect();
        }
    }
}