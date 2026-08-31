using Code.UI.UIStateMachine;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.Setting
{
    public class InGameSetting : SettingView, ISubUIState
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        public UIStateType StateType => UIStateType.Setting;
        public GameObject GameObject => gameObject;

        private bool _isSubFocused;
        public async UniTask OnEnter()
        {
            Debug.Log("Enter setting");
            canvas.enabled = true;
            OnRevertScreen?.Invoke();
            await element.RemoveState(UIStringKeys.HideKey);
            IsCanceling = false;
            InitializeEvents();
            uiInput.OnCancelPressed += HandleCancel;
            uiInput.OnPausePressed += HandleCancel;
        }

        public async UniTask OnExit()
        {
            uiInput.OnCancelPressed -= HandleCancel;
            uiInput.OnPausePressed -= HandleCancel;
            DisposeEvents();
            await element.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }

        private void OnDestroy()
        {
            uiInput.OnCancelPressed -= HandleCancel;
            uiInput.OnPausePressed -= HandleCancel;
        }

        private void HandleCancel()
        {
            if (_isSubFocused || IsKeyRebinding) return;
            IsCanceling = true;
            uiChannel.RaiseEvent(UIEvents.SubUICancelEvent);
        }

        protected override void HandleSubElementFocused(bool obj)
        {
            base.HandleSubElementFocused(obj);
            _isSubFocused = obj;
        }
    }
}
