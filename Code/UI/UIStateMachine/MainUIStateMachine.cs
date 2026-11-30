using Cysharp.Threading.Tasks;
using Code.UI.InGame.Fade;
using DependencyInjection.Runtime;
using EventSystem;
using UnityEngine;

namespace Code.UI.UIStateMachine
{
    public class MainUIStateMachine : UIStateMachine<IMainUIState, UIChangeEvent>
    {
        [Inject] private FadeUI _fadeUI;

        private bool _isHide;

        protected override async void Start()
        {
            base.Start();
            var destroyToken = this.GetCancellationTokenOnDestroy();
            try
            {
                await UniTask.NextFrame(destroyToken);
                if (!this) return;
                if (CurrentState == null)
                    await InitializeStates();
                if (!this || CurrentState == null || CurrentState.GameObject == null)
                    return;

                // UI visibility must not block initialization of the active
                // state's time policy. A missing ShowCurrentUI signal otherwise
                // leaves the game paused after the scene intro.
                if (_isHide)
                    await CurrentState.OnExit();

                // The start fade can keep time paused while the initial UI state
                // is initialized. Wait until it finishes, then apply the active
                // state's time policy so a scale of 0 left by the intro cannot persist.
                await UniTask.WaitUntil(() => !IsSceneTransitionActive, cancellationToken: destroyToken);
                if (!this || CurrentState == null || CurrentState.GameObject == null)
                    return;

                Time.timeScale = CurrentState.DoesStop ? 0f : 1f;
            }
            catch (System.OperationCanceledException) when (destroyToken.IsCancellationRequested)
            {
                // Destroying the state machine (for example, when leaving Play
                // mode) cancels the pending UniTask waits as part of normal teardown.
            }
        }

        protected async override UniTask HandleExitState(IMainUIState prevState)
        {
            await base.HandleExitState(prevState);
            uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(false, false));
        }

        protected async override UniTask HandleNewState(IMainUIState newState)
        {
            if (newState.DoesStop && !IsSceneTransitionActive)
                Time.timeScale = 0f;
            await base.HandleNewState(newState);
            if (!newState.DoesStop && !IsSceneTransitionActive)
                Time.timeScale = 1f;

            // Time.timeScale = newState.DoesStop ? 0f : 1f;
            uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(!newState.OffPlayerInput, true));
        }

        public void HideCurrentUI()
        {
            if (CurrentState != null && CurrentState.GameObject != null)
                CurrentState.OnExit().Forget();
            _isHide = true;
            uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(false, false));
        }

        public void ShowCurrentUI()
        {
            if (CurrentState != null && CurrentState.GameObject != null)
            {
                CurrentState.OnEnter().Forget();
                uiEventChannel.RaiseEvent(UIEvents.InputChangeEvent.Initializer(!CurrentState.OffPlayerInput, true));
                if (!IsSceneTransitionActive)
                    Time.timeScale = CurrentState.DoesStop ? 0f : 1f;
            }

            _isHide = false;
        }

        private bool IsSceneTransitionActive => _fadeUI != null && _fadeUI.IsSceneTransitionActive;
    }
}
