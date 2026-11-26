using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EasyTextEffects;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.StageResult
{
    [DisallowMultipleComponent]
    public class RewardItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private UIViewElement element;
        [SerializeField] private TextEffectHelper effect;
        [SerializeField] private float delay = 0.125f;

        public Action OnRewardShown;
        
        private void Awake()
        {
            if (rewardText == null)
                rewardText = GetComponentInChildren<TextMeshProUGUI>(true);
        }

        public void SetReward(string rewardTextValue)
        {
            if (string.IsNullOrWhiteSpace(rewardTextValue))
            {
                if (rewardText != null)
                    rewardText.text = string.Empty;

                gameObject.SetActive(false);
                return;
            }

            gameObject.SetActive(true);

            if (rewardText == null)
            {
                Debug.LogError($"{nameof(RewardItem)} requires a {nameof(TextMeshProUGUI)}.", this);
                return;
            }

            rewardText.text = rewardTextValue;
            element.RemoveState(UIStringKeys.ShowKey).Forget();
        }

        public async UniTask SetElementShow(bool show)
        {
            if (show)
            {
                element.AddState(UIStringKeys.EffectKey, 10).Forget();
                element.AddState(UIStringKeys.ShowKey).Forget();
                element.PlayEffect(UIStringKeys.ShowKey).Forget();
            }
            else element.RemoveState(UIStringKeys.ShowKey).Forget();
            
            if (show)
            {
                await effect.RefreshTextEffect();
                await UniTask.WaitForSeconds(delay, true);
                OnRewardShown?.Invoke();
                element.PlayEffect(UIStringKeys.EffectKey, true).Forget();
                await element.RemoveState(UIStringKeys.EffectKey);
            }
            else  rewardText.text = string.Empty;
        }


    }
}
