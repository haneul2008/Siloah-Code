using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;

namespace Code.UI.UIStateMachine
{
    public class MainUIStateMachine : UIStateMachine<IMainUIState, UIChangeEvent>
    {
        private bool _isHide;

        protected override async void Start()
        {
            // Debug.Log("MainUIStateMachine OnEnable");
            base.Start();
            await UniTask.NextFrame();
            await UniTask.WaitUntil(() => !_isHide);
            if (CurrentState == null)
                await InitializeStates();
            Time.timeScale = CurrentState.DoesStop ? 0f : 1f;
        }

        protected async override UniTask HandleExitState(IMainUIState prevState)
        {
            await base.HandleExitState(prevState);
            uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(false, false));
        }

        protected async override UniTask HandleNewState(IMainUIState newState)
        {
            if (newState.DoesStop)
                Time.timeScale = 0f;
            await base.HandleNewState(newState);
            if (!newState.DoesStop)
                Time.timeScale = 1f;

            // Time.timeScale = newState.DoesStop ? 0f : 1f;
            uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(!newState.OffPlayerInput, true));
        }

        public void HideCurrentUI()
        {
            CurrentState?.OnExit();
            _isHide = true;
            uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(false, false));
        }

        public void ShowCurrentUI()
        {
            if (CurrentState != null)
            {
                CurrentState.OnEnter();
                uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(!CurrentState.OffPlayerInput, true));
            }

            _isHide = false;
        }
    }
}
