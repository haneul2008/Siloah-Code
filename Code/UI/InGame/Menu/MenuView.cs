using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu
{
    public class MenuView : SubUIStateMachine, ISelectableState
    {
        [SerializeField] private UIViewElement canvasElement;
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIInputSO uiInput;
        [SerializeField] private GameEventChannelSO uiChannel;
        // [SerializeField] private MenuTabList menuTabList;

        // private int _currentIndex = 0;

        public Selectable DefaultFocusable => CurrentState is not ISelectableState focusableState
            ? null
            : focusableState.DefaultFocusable;

        public override UIStateType StateType => UIStateType.Menu;
        public override bool DoesStop => true;
        public override bool OffPlayerInput => true;

        public override async UniTask OnEnter()
        {
            await base.OnEnter();
            canvas.enabled = true;
            // uiChannel.RaiseEvent(UIEvents.SubUIChangeEvent.Initializer(UIStateType.SkillEquip));
            canvasElement.PlayEffect(UIStringKeys.ShowKey).Forget();
            await canvasElement.RemoveState(UIStringKeys.HideKey);
            uiChannel.AddListener<SubUICancelEvent>(HandleSubUICancel);
            uiInput.OnMenuPressed += HandleTabPressed;
            // if (menuTabList.TabList.Count > 1)
            //     uiInput.OnTabMovePressed += HandleTabMove;
        }

        public override async UniTask OnExit()
        {
            uiChannel.RemoveListener<SubUICancelEvent>(HandleSubUICancel);
            uiInput.OnMenuPressed -= HandleTabPressed;
            // if (menuTabList.TabList.Count > 1)
            //     uiInput.OnTabMovePressed -= HandleTabMove;
            await base.OnExit();
            canvasElement.PlayEffect(UIStringKeys.HideKey).Forget();
            await canvasElement.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }

        // private void HandleTabMove(int obj)
        // {
        //     if (IsChangingState) return;
        //     TabMove((_currentIndex + obj + menuTabList.TabList.Count) % menuTabList.TabList.Count);
        // }

        // private void TabMove(int newIndex)
        // {
        //     _currentIndex = newIndex;
        //     uiChannel.RaiseEvent(UIEvents.SubUIChangeEvent.Initializer(menuTabList.TabList[newIndex]));
        // }

        private void HandleTabPressed()
        {
            uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.MainHud));
        }

        private void HandleSubUICancel(SubUICancelEvent obj) =>
            uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.MainHud));
    }
}
