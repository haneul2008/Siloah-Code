using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Conversation.Dialogue
{
    public class DialogueView : MonoBehaviour, IMainUIState, ISelectableState
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private GameEventChannelSO dialogueChannel;
        [SerializeField] private UIStateType defaultState = UIStateType.MainHud;
        [SerializeField] private Selectable empty;

        [Header("Dialogue Elements")] [SerializeField]
        private DialogueBox dialogueBox;
        [SerializeField] private ChoiceList choiceList;

        public UIStateType StateType => UIStateType.Dialogue;
        public GameObject GameObject => this ? gameObject : null;
        public bool DoesStop => false;
        public bool OffPlayerInput => true;

        private string[] _choices;

        public Selectable DefaultFocusable
        {
            get
            {
                
                return choiceList.DefaultSelectable==null?empty:choiceList.DefaultSelectable;
            }
        }
        
        private bool _isOpened;
        private void Awake()
        {
            dialogueChannel.AddListener<DialogueShowEvent>(HandleDialogueShow);
            dialogueChannel.AddListener<DialogueEndEvent>(HandleDialogueEnd);

            dialogueBox.OnTextEffectEnded += HandleTextEffectEnded;

            choiceList.SkipPressed += HandleSkip;
            choiceList.ChoicePressed += HandleChoice;
        }

        private void OnDestroy()
        {
            dialogueChannel.RemoveListener<DialogueShowEvent>(HandleDialogueShow);
            dialogueChannel.RemoveListener<DialogueEndEvent>(HandleDialogueEnd);
            
            dialogueBox.OnTextEffectEnded -= HandleTextEffectEnded;
        }

        private void HandleDialogueShow(DialogueShowEvent obj)
        {
            if (!_isOpened)
                uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(UIStateType.Dialogue));
            choiceList.ReadyForEnd();
            dialogueBox.SetDialogue(obj.Text, obj.Character, obj.Side).Forget();
            _choices = obj.ChoicesText;
        }

        private void HandleDialogueEnd(DialogueEndEvent obj)
        {
            if (_isOpened)
                uiChannel.RaiseEvent(UIEvents.UIStateChangeEvent.Initializer(defaultState));
            dialogueBox.ResetDialogue();
        }

        private void HandleTextEffectEnded()
        {
            choiceList.SetChoiceList(_choices);
        }

        private void HandleSkip()
        {
            dialogueBox.SkipText();
        }

        private void HandleChoice(int obj)
        {
            dialogueChannel.RaiseEvent(DialogueEvents.DialogueInputEvent.Initializer(obj));
        }

        public async UniTask OnEnter()
        {
            _isOpened = true;
            canvas.enabled = true;
            await element.RemoveState(UIStringKeys.HideKey);
        }

        public async UniTask OnExit()
        {
            await element.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
            _isOpened = false;
        }

    }
}
