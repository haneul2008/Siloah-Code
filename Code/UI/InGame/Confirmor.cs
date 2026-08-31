using Code.Setting;
using Cysharp.Threading.Tasks;
using Input;
using UnityEngine;

namespace Code.UI.InGame
{
    public class Confirmor : MonoBehaviour
    {
        [SerializeField] protected CanvasGroup canvasGroup;
        [SerializeField] protected PointerHandler applyButton;
        [SerializeField] protected PointerHandler revertButton;
        [SerializeField] protected UIInputSO inputSo;
        [SerializeField] private bool offAfterSuccess = true;

        private int _choice = -1;

        public async UniTask<bool> TryConfirm()
        {
            _choice = -1;
            canvasGroup.alpha = 1;
            canvasGroup.interactable = true;
            applyButton.Pressed += HandleConfirm;
            revertButton.Pressed += HandleCancel;
            inputSo.OnCancelPressed += HandleCancel;

            applyButton.Select();

            var choose = UniTask.WaitUntil(() => _choice > -1);
            var additionalCondition = GetAdditionalCondition();

            await UniTask.WhenAny(choose, additionalCondition);
            applyButton.Pressed -= HandleConfirm;
            revertButton.Pressed -= HandleCancel;
            inputSo.OnCancelPressed -= HandleCancel;

            if (offAfterSuccess || _choice != 1)
            {
                ResetCondition();
                canvasGroup.alpha = 0;
                canvasGroup.interactable = false;
            }

            return _choice == 1;
        }

        protected virtual void ResetCondition()
        {
        }

        private void OnDestroy()
        {
            applyButton.Pressed -= HandleConfirm;
            revertButton.Pressed -= HandleCancel;
            inputSo.OnCancelPressed -= HandleCancel;
        }

        protected virtual UniTask GetAdditionalCondition()
        {
            return UniTask.WaitUntil(() => _choice > -1);
        }

        protected void HandleConfirm()
        {
            _choice = 1;
        }

        protected void HandleCancel()
        {
            _choice = 0;
        }
    }
}
