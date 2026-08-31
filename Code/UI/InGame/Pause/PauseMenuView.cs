using Code.Stages;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

namespace Code.UI.InGame.Pause
{
    public class PauseMenuView : MonoBehaviour, ISubUIState, ISelectableState
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private UIInputSO uiInput;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO saveChannel;
        [SerializeField] private PauseButton[] pauseButtons;
        [SerializeField] private UIStateType defaultState;

        [Header("Scene change")] [SerializeField]
        private Confirmor quitConfirmor;

        [SerializeField] private StageActiveManagerSO stageActiveManager;
        [SerializeField] private StageDataSO mapData;
        [SerializeField] private StageDataSO titleData;
        [SerializeField] private bool saveWhenQuit = true;

        private bool _isClosing;

        public UIStateType StateType => UIStateType.Pause;
        public GameObject GameObject => gameObject;
        public Selectable DefaultFocusable => pauseButtons?[0].PointerHandler;

        private void Awake()
        {
            foreach (var pb in pauseButtons)
                pb.OnPressed += HandlePressed;
        }

        private void OnDestroy()
        {
            uiInput.OnPausePressed -= HandlePause;
            foreach (var pb in pauseButtons)
                pb.OnPressed -= HandlePressed;
        }

        private void HandlePressed(UIStateType obj)
        {
            if (_isClosing) return;

            switch (obj)
            {
                case UIStateType.Setting:
                    Debug.Log("Going to Setting");
                    uiChannel.RaiseEvent(UIEvents.SubUIChangeEvent.Initializer(UIStateType.Setting));
                    break;
                case UIStateType.None:
                    BeginClose();
                    uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(defaultState));
                    break;
                case UIStateType.Map:
                    TryQuit(mapData);
                    break;
                case UIStateType.Title:
                    TryQuit(titleData);
                    break;
            }
        }

        private async void TryQuit(StageDataSO stageDataSo)
        {
            BeginClose();
            uiInput.OnPausePressed -= HandlePause;
            uiInput.OnCancelPressed -= HandlePause;
            var quit = await quitConfirmor.TryConfirm();
            if (quit)
            {
                await UniTask.NextFrame();
                if (saveWhenQuit)
                    saveChannel.RaiseEvent(SaveDataEvents.GameSaveDataEvent);
                stageActiveManager.MoveScene(stageDataSo);
            }
            else
            {
                SetButtonsPressable(true);
                _isClosing = false;
                uiInput.OnPausePressed += HandlePause;
                uiInput.OnCancelPressed += HandlePause;
                DefaultFocusable.Select();
            }
        }

        public async UniTask OnEnter()
        {
            _isClosing = false;
            SetButtonsPressable(true);
            uiInput.OnCancelPressed += HandlePause;
            uiInput.OnPausePressed += HandlePause;
            canvas.enabled = true;
            try
            {
                await element.RemoveState(UIStringKeys.HideKey);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }
        }

        public async UniTask OnExit()
        {
            BeginClose();
            uiInput.OnCancelPressed -= HandlePause;
            uiInput.OnPausePressed -= HandlePause;
            try
            {
                await element.AddState(UIStringKeys.HideKey);
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
            }

            canvas.enabled = false;
        }

        private void HandlePause()
        {
            BeginClose();
            Debug.Log("pause");
            uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(defaultState));
            // uiChannel.RaiseEvent(UIEvents.SubUICancelEvent);
        }

        private void BeginClose()
        {
            if (_isClosing) return;

            _isClosing = true;
            SetButtonsPressable(false);
        }

        private void SetButtonsPressable(bool canBePressed)
        {
            if (pauseButtons == null) return;

            foreach (var pauseButton in pauseButtons)
                pauseButton?.PointerHandler?.SetCanBePressed(canBePressed);
        }
    }
}
