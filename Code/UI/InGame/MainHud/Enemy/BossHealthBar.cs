using Code.Enemies.Core.BossSystem;
using Code.UI.InGame.MainHud.PointBars;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Enemy
{
    public class BossHealthBar : MonoBehaviour
    {
        [SerializeField] private StatPointBar healthBar;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private UIViewElement element;
        [SerializeField] private BossDataSO boss;

        private int _visibilityVersion;

        public BossDataSO TargetBoss => boss;

        public void Initialize()
        {
            healthBar.Initialize();
            nameText.text = string.Empty;
        }

        public void SetHealth(int current, int max)
        {
            healthBar.SetMaxValue(max);
            healthBar.SetValue(current);
        }

        public void SetName(string displayName)
        {
            nameText.text = displayName;
        }

        public async void SetVisible(bool visible)
        {
            int version = ++_visibilityVersion;
            if (!visible)
            {
                bool cancelled = await element.RemoveState(UIStringKeys.ShowKey)
                    .AttachExternalCancellation(this.GetCancellationTokenOnDestroy())
                    .SuppressCancellationThrow();
                if (cancelled || version != _visibilityVersion) return;
            }
            gameObject.SetActive(visible);
            if (visible)
                element.AddState(UIStringKeys.ShowKey).Forget();
        }
    }
}
