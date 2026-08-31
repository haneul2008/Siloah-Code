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
                state.OnExit().Forget();
                state.GameObject.SetActive(false);
            }
            
            _initialized = true;
        }

        protected async UniTask InitializeStates()
        {
            if(!_initialized) Initialize();
            if (!StateDictionary.TryGetValue(initialStateType, out var state))
            {
                Debug.Log($"There is no state for {initialStateType}");
                return;
            }
            state.GameObject.SetActive(true);
            CurrentState = state;
            CurrentStateType = state.StateType;
            PreviousState = state;
            await state.OnEnter();
            uiEventChannel.RaiseEvent(UIEvents.UIStateChangeEndedEvent.Initializer(state));
        }

        private void OnDestroy()
        {
            uiEventChannel.RemoveListener<TEvt>(HandleUIStateChangeEvent);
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
                }

                if (CurrentState == null || newStateType != CurrentState.StateType)
                {
                    newState.GameObject.SetActive(true);
                    PreviousState = CurrentState;
                    CurrentState = newState;
                    CurrentStateType = newStateType;
                    await HandleNewState(newState);
                    uiEventChannel.RaiseEvent(UIEvents.UIStateChangeEndedEvent.Initializer(newState));
                }

                if (PreviousState != null)
                {
                    await UniTask.NextFrame();
                    PreviousState.GameObject.SetActive(false);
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
            await CurrentState.OnExit();
        }

        protected async virtual UniTask HandleNewState(T newState)
        {
            await newState.OnEnter();
        }
    }
}
