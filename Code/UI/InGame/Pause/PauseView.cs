using System.Collections.Generic;
using Ami.BroAudio;
using Ami.BroAudio.Runtime;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Pause
{
    public class PauseView : SubUIStateMachine, ISelectableState
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;

        #region UI State

        public override UIStateType StateType => UIStateType.Pause;
        public override bool DoesStop => true;
        public override bool OffPlayerInput => true;

        #endregion

        public override async UniTask OnEnter()
        {
            BroAudio.Pause(BroAudioType.SFX);
            canvas.enabled = true;
            List<UniTask> tasks = new List<UniTask>();
            tasks.Add(element.RemoveState(UIStringKeys.HideKey));
            tasks.Add(base.OnEnter());
            await UniTask.WhenAll(tasks);
            uiEventChannel.AddListener<SubUICancelEvent>(HandleSubUICancel);
        }

        public override async UniTask OnExit()
        {
            List<UniTask> tasks = new List<UniTask>();
            tasks.Add(base.OnExit());
            tasks.Add(element.AddState(UIStringKeys.HideKey));
            await  UniTask.WhenAll(tasks);
            canvas.enabled = false;
            uiEventChannel.RemoveListener<SubUICancelEvent>(HandleSubUICancel);
            BroAudio.UnPause(BroAudioType.SFX);
        }

        private void HandleSubUICancel(SubUICancelEvent obj)
        {
            if (CurrentStateType != UIStateType.Pause)
                uiEventChannel.RaiseEvent(UIEvents.SubUIChangeEvent.Initializer(UIStateType.Pause));
        }


        public Selectable DefaultFocusable
        {
            get
            {
                if (CurrentState is not ISelectableState focusableState)
                {
                    Debug.Log("[PauseView] Current state is not ISelectableState");
                    return null;
                }

                Debug.Log("[PauseView] Current state is ISelectableState");
                return focusableState.DefaultFocusable;
            }
        }
    }
}