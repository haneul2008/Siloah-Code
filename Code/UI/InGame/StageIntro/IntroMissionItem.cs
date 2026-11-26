using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.StageIntro
{
    public class IntroMissionItem : MissionItem
    {
        [SerializeField] private TextEffectHelper effect;
        public void PrepareIntro()
        {
            if (MissionView.Mission == null || element == null)
                return;

            element.AddState(UIStringKeys.HideKey).Forget();
        }

        public async UniTask<bool> PlayIntro(bool isLastItem = false)
        {
            if (MissionView.Mission == null)
                return true;

            gameObject.SetActive(true);

            if (element == null)
                return true;

            await element.RemoveState(UIStringKeys.HideKey, true);
            element.PlayEffect(UIStringKeys.ShowKey, true).Forget();

            if (effect == null)
            {
                Debug.LogWarning($"TextEffectHelper is missing on {name}. Continuing the stage intro.", this);
                return true;
            }

            return await effect.RefreshTextEffect(isLastItem ? 2f : 30f);
        }
    }
}
