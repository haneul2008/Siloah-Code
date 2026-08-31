using System;
using System.Collections.Generic;
using Code.Stages;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Map
{
    public class MapView : ViewBase, IMainUIState, ISelectableState
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private MapListSection mapListSection;
        [SerializeField] private StageDesc stageDesc;
        [SerializeField] private MapSectionGroup mapSectionGroup;
        [SerializeField] private UIInputSO inputSO;
        [SerializeField] private GameEventChannelSO uiChannel;
        
        public Selectable DefaultFocusable => mapSectionGroup.DefaultFocusable;

        public UIStateType StateType => UIStateType.Map;
        public GameObject GameObject => gameObject;

        public Action<StageDataSO> OnStageFocus;
        public Action<StageDataSO> OnStagePress;

        public async UniTask OnEnter()
        {
            canvas.enabled = true;
            await element.RemoveState(UIStringKeys.HideKey);
            DefaultFocusable?.Select();
            inputSO.OnPausePressed += HandlePause;
        }

        public async UniTask OnExit()
        {
            inputSO.OnPausePressed -= HandlePause;
            await element.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }

        public bool DoesStop => false;
        public bool OffPlayerInput => true;
        
        protected override List<IUIBindable> InitializeBindables()
        {
            var result = base.InitializeBindables();
            mapListSection.OnFocus += HandleStageFocus;
            mapListSection.OnPress += HandleStagePress;
            result.Add(mapListSection);
            result.Add(stageDesc);

            return result;
        }

        protected override void HandleBinding(Enum key, object value)
        {
            base.HandleBinding(key, value);
            if (!Equals(key, MapUIProperty.LastStage)) return;
            if (value is not StageDataSO last) return;
            Debug.Log($"last stage was {last}");
            mapListSection.SetDefaultStamp(last);
        }

        private void HandlePause()
        {
            uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.Pause));
        }

        private void OnDestroy()
        {
            inputSO.OnPausePressed -= HandlePause;
            mapListSection.OnFocus -= HandleStageFocus;
            mapListSection.OnPress -= HandleStagePress;
        }

        private void HandleStageFocus(StageDataSO obj) => OnStageFocus?.Invoke(obj);

        private void HandleStagePress(StageDataSO obj) => OnStagePress?.Invoke(obj);
    }
}
