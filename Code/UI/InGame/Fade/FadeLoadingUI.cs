using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Fade
{
    public class FadeLoadingUI : MonoBehaviour
    {
        [SerializeField] private UIViewElement fadeUIElement;
        [SerializeField] private UIAnimation loadingAnimation;
        [SerializeField] private Slider loadingBar;
        [SerializeField] private LoadingText loadingText;
        
        private void Awake()
        {
            SetProgress(0f);
        }

        public void Show()
        {
            if (fadeUIElement != null)
                fadeUIElement.AddState(UIStringKeys.LoadingKey).Forget();

            if (loadingAnimation != null)
                loadingAnimation.PlayAnimation();
            
            if (loadingText != null)
                loadingText.Show();
        }

        public void Hide()
        {
            if (fadeUIElement != null)
                fadeUIElement.RemoveState(UIStringKeys.LoadingKey).Forget();

            if (loadingAnimation != null)
                loadingAnimation.StopAnimation();
            
            if (loadingText != null)
                loadingText.Hide();
            SetProgress(0f);
        }

        public async UniTask HideAsync()
        {
            if (fadeUIElement != null)
                await fadeUIElement.RemoveState(UIStringKeys.LoadingKey, true);

            if (loadingAnimation != null)
                loadingAnimation.StopAnimation();

            SetProgress(0f);
        }

        public void SetProgress(float progress)
        {
            if (loadingBar == null)
                return;

            loadingBar.value = Mathf.Clamp01(progress);
        }
    }
}
