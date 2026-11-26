using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Code.UI.InGame.ETC
{
    public class BossDefeat : MonoBehaviour
    {
        
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private float stopDuration = 1.5f;
        [SerializeField] private float eventDelay = 0.5f;
        [SerializeField] private UnityEvent OnFade;

        public async void Show()
        {
            canvas.enabled = true;
            // Time.timeScale = 0;
            Fade();
            await element.AddState(UIStringKeys.ShowKey, 1, true);
            await element.AddState(UIStringKeys.EffectKey, 10, true);
            await UniTask.WaitForSeconds(stopDuration, true);
            // Time.timeScale = 1;
            await  element.RemoveState(UIStringKeys.EffectKey, true);
            await element.RemoveState(UIStringKeys.ShowKey, true);
            // canvas.enabled = false;
        }

        private async void Fade()
        {
            element.AddState(UIStringKeys.FadeKey).Forget();
            await UniTask.WaitForSeconds(eventDelay, true);
            OnFade.Invoke();
        }

#if UNITY_EDITOR
        [Header("DEBUG")] [SerializeField] private bool debugKey = false;
        private void Update()
        {
            if (!debugKey) return;
            if (Keyboard.current.bKey.wasPressedThisFrame)
                Show();
        }
#endif
    }
}