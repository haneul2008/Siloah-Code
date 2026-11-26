using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Conversation.Fragment
{
    public class FragmentView : MonoBehaviour, IMainUIState, ISelectableState
    {
        
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private UIStateType defaultState = UIStateType.MainHud;
        [SerializeField] private PointerHandler empty;
        [SerializeField] private TextMeshProUGUI title;
        [SerializeField] private TextMeshProUGUI body;
        [SerializeField] private UIInputSO inputSo;

        public UIStateType StateType => UIStateType.Fragment;
        public GameObject GameObject => this ? gameObject : null;
        public bool DoesStop => false;
        public bool OffPlayerInput => true;

        public Selectable DefaultFocusable => empty;

        private bool _isOpened;
        private void Awake()
        {
            dialogueChannel.AddListener<FragmentShowEvent>(HandleFragmentShow);
        }

        private void OnDestroy()
        {
            dialogueChannel.RemoveListener<FragmentShowEvent>(HandleFragmentShow);
        }

        private void HandleFragmentShow(FragmentShowEvent obj)
        {
            if (!_isOpened)
                uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.Fragment));
            // dialogueBox.SetDialogue(obj.Body, obj.Character, obj.Side).Forget();
            title.text = obj.Title;
            body.text = obj.Body;
        }
        

        public async UniTask OnEnter()
        {
            _isOpened = true;
            canvas.enabled = true;
            await element.RemoveState(UIStringKeys.HideKey);
            inputSo.OnCancelPressed += CloseFragment;
            inputSo.OnSubmitPressed += CloseFragment;
        }

        private void CloseFragment()
        {
            if (_isOpened)
            {
                uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(defaultState));
                dialogueChannel.RaiseEvent(DialogueEvents.FragmentEndEvent);
            }
        }

        public async UniTask OnExit()
        {
            inputSo.OnCancelPressed -= CloseFragment;
            inputSo.OnSubmitPressed -= CloseFragment;
            await element.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
            _isOpened = false;
        }

    }
}