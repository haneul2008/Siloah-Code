using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;

namespace Code.UI.UIStateMachine
{
    public abstract class UIStateMachine<T, TEvt> : MonoBehaviour where T : IUIState where TEvt : UIChangeEvent
    {
        [SerializeField] protected UIStateType initialStateType = UIStateType.None;
        [SerializeField] protected GameEventChannelSO uiEventChannel;
        protected bool IsChangingState = false;
        protected Dictionary<UIStateType, T> StateDictionary = new Dictionary<UIStateType, T>();
        protected T PreviousState;
        public T CurrentState { get; protected set; }
        protected UIStateType CurrentStateType;
        
        private bool _initialized = false;
        protected virtual void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            if(_initialized) return;
            uiEventChannel.AddListener<TEvt>(HandleUIStateChangeEvent);

            var states = GetComponentsInChildren<T>(true);
            StateDictionary.Clear();

            for (var i = 0; i < states.Length; i++)
            {
                var state = states[i];
                if (state == null) continue;

                if (StateDictionary.ContainsKey(state.StateType))
                {
                    Debug.LogWarning($"Duplicate UI state registration for {state.StateType}. Using first instance.",
                        this);
                    continue;
                }

                StateDictionary.Add(state.StateType, state);
                if (!TryGetLiveGameObject(state, out var gameObject))
                    continue;

                state.OnExit().Forget();
                gameObject.SetActive(false);
            }
            
            _initialized = true;
        }

        protected async UniTask InitializeStates()
        {
            if(!_initialized) Initialize();
            if (!StateDictionary.TryGetValue(initialStateType, out var state))
            {
                return;
            }
            if (!TryGetLiveGameObject(state, out var gameObject))
                return;

            gameObject.SetActive(true);
            CurrentState = state;
            CurrentStateType = state.StateType;
            PreviousState = state;
            await state.OnEnter();
            if (!this) return;
            uiEventChannel.RaiseEvent(UIEvents.UIStateChangeEndedEvent.Initializer(state));
        }

        private void OnDestroy()
        {
            uiEventChannel.RemoveListener<TEvt>(HandleUIStateChangeEvent);
        }

        protected static bool TryGetLiveGameObject(T state, out GameObject gameObject)
        {
            gameObject = null;
            if (state == null)
                return false;

            gameObject = state.GameObject;
            return gameObject != null;
        }

        private async void HandleUIStateChangeEvent(TEvt obj)
        {
            if (IsChangingState) return;
            var newStateType = obj.NewStateType;
            if (obj.NewStateType == UIStateType.None && PreviousState != null)
                newStateType = PreviousState.StateType;

            if (!StateDictionary.TryGetValue(newStateType, out var newState)) return;

            IsChangingState = true;
            try
            {
                if (CurrentState != null && CurrentState.StateType != newStateType)
                {
                    await HandleExitState(CurrentState);
                    if (!this) return;
                }

                if ((CurrentState == null || newStateType != CurrentState.StateType) &&
                    TryGetLiveGameObject(newState, out var newGameObject))
                {
                    newGameObject.SetActive(true);
                    PreviousState = CurrentState;
                    CurrentState = newState;
                    CurrentStateType = newStateType;
                    await HandleNewState(newState);
                    if (!this) return;
                    uiEventChannel.RaiseEvent(UIEvents.UIStateChangeEndedEvent.Initializer(newState));
                }

                if (PreviousState != null)
                {
                    await UniTask.NextFrame();
                    if (!this) return;
                    if (TryGetLiveGameObject(PreviousState, out var previousGameObject))
                        previousGameObject.SetActive(false);
                }
            }
            catch (System.Exception e)
            {
                Debug.LogException(e, this);
            }
            finally
            {
                IsChangingState = false;
            }
        }

        protected async virtual UniTask HandleExitState(T prevState)
        {
            if (!TryGetLiveGameObject(prevState, out _))
                return;

            await prevState.OnExit();
        }

        protected async virtual UniTask HandleNewState(T newState)
        {
            if (!TryGetLiveGameObject(newState, out _))
                return;

            await newState.OnEnter();
        }
    }
}
