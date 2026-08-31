using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.UI.InGame.ETC
{
    public class BossDefeat : MonoBehaviour
    {
        
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private float stopDuration = 1.5f;

        public async void Show()
        {
            canvas.enabled = true;
            // Time.timeScale = 0;
            await element.AddState(UIStringKeys.ShowKey, 1, true);
            await element.AddState(UIStringKeys.EffectKey, 10, true);
            await UniTask.WaitForSeconds(stopDuration, true);
            // Time.timeScale = 1;
            await element.ClearStates(true);
            canvas.enabled = false;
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