using Code.Stages;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Title
{
    public class TitleView : MonoBehaviour, IMainUIState, ISelectableState
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private StageActiveManagerSO stageActiveManager;
        [SerializeField] private StageDataSO tutorialStage;
        [SerializeField] private StageDataSO mapStage;
        [Header("Buttons")] [SerializeField] private PointerHandler startButton;
        [SerializeField] private PointerHandler settingButton;
        [SerializeField] private PointerHandler quitButton;
        public Selectable DefaultFocusable => startButton;

        public UIStateType StateType => UIStateType.Title;
        public GameObject GameObject => gameObject;
        public bool DoesStop => false;
        public bool OffPlayerInput => true;

        public async UniTask OnEnter()
        {
            canvas.enabled = true;
            await element.RemoveState(UIStringKeys.HideKey);
            startButton.Pressed += HandleStart;
            settingButton.Pressed += HandleSetting;
            quitButton.Pressed += HandleQuit;
        }

        public async UniTask OnExit()
        {
            startButton.Pressed -= HandleStart;
            settingButton.Pressed -= HandleSetting;
            quitButton.Pressed -= HandleQuit;
            await element.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }

        private void HandleStart()
        {
            Debug.Log($"Last Stage : {stageActiveManager.LastStageData}");
            if (stageActiveManager.LastStageData != null &&  stageActiveManager.LastStageData != tutorialStage)
                stageActiveManager.MoveScene(mapStage);
            else
                stageActiveManager.MoveScene(tutorialStage);
        }

        private void HandleSetting()
        {
            uiChannel.RaiseEvent(UIEvents.UIFadeInOutEvent.Initializer(() =>
            {
                uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.Setting));
            }));
        }

        private void HandleQuit()
        {
            uiChannel.RaiseEvent(UIEvents.UIFadeStartEvent.Initializer(false,
                () => Application.Quit()));
        }
    }
}