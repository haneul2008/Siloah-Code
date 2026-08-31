using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.Reward
{
    [DisallowMultipleComponent]
    public class RewardItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private UIViewElement element;
        
        public string RewardText { get; private set; }

        private void Awake()
        {
            if (rewardText == null)
                rewardText = GetComponentInChildren<TextMeshProUGUI>(true);
        }

        public void SetReward(string rewardTextValue)
        {
            RewardText = rewardTextValue;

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
        }

        public async UniTask SetElementShow(bool show)
        {
            if (show) await element.AddState(UIStringKeys.ShowKey);
            else await element.RemoveState(UIStringKeys.ShowKey);
        }
    }
}
