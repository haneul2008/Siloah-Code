using System;
using Code.Combat;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using GondrLib.Dependencies;
using Input;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class MainHudView : ViewBase, IMainUIState
    {
        #region UI State

        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement canvasElement;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private UIInputSO uiInput;
        [SerializeField] private ControlReferenceView controlReferenceView;
        public UIStateType StateType => UIStateType.MainHud;
        public GameObject GameObject => this ? gameObject : null;
        public bool DoesStop => false;
        public bool OffPlayerInput => false;

        private bool _canOpenMenu = false;
        private bool _isInBattle = false;
        public bool IsOpen => canvas != null && canvas.isActiveAndEnabled;

        private void Awake()
        {
            controlReferenceView.OnListChanged += HandleListChanged;
            combatChannel.AddListener<CombatStartEvent>(HandleCombatStart);
            combatChannel.AddListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void OnDestroy()
        {
            uiInput.OnMenuPressed -= HandleTabPressed;
            uiInput.OnPausePressed -= HandlePausePressed;
            controlReferenceView.OnListChanged -= HandleListChanged;
            combatChannel.RemoveListener<CombatStartEvent>(HandleCombatStart);
            combatChannel.RemoveListener<CombatEndEvent>(HandleCombatEnd);
        }

        private void HandleCombatStart(CombatStartEvent obj)
        {
            _isInBattle = true;
            controlReferenceView.SetActive(false);
        }

        private void HandleCombatEnd(CombatEndEvent obj)
        {
            _isInBattle = false;
            controlReferenceView.SetActive(true);
        }

        public async UniTask OnEnter()
        {
            canvas.enabled = true;
            await canvasElement.RemoveState(UIStringKeys.HideKey);
            uiInput.OnMenuPressed += HandleTabPressed;
            uiInput.OnPausePressed += HandlePausePressed;
        }

        public async UniTask OnExit()
        {
            uiInput.OnMenuPressed -= HandleTabPressed;
            uiInput.OnPausePressed -= HandlePausePressed;
            await canvasElement.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }

        private void HandleListChanged(bool obj)
        {
            _canOpenMenu = obj;
        }


        private void HandleTabPressed()
        {
            if (!IsOpen) return;
            if (_isInBattle) return;
            if (!_canOpenMenu) return;

            uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.Menu));
        }

        private void HandlePausePressed()
        {
            if(!IsOpen) return;
            uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.Pause));
        }

        #endregion

        // public void 
    }
}
