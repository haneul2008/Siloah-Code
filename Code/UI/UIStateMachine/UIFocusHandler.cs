using Code.UI.Interface;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Code.UI.UIStateMachine
{
    public class UIFocusHandler : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private UnityEngine.EventSystems.EventSystem eventSystem;
        [SerializeField] private InputSystemUIInputModule inputModule;

        private Selectable _lastSelectedObject;
        private ISelectableState _selectableState;
        private bool _isFocusScheduled;

        public Selectable LastFocusedObject
        {
            get
            {
                if (!_lastSelectedObject)
                    _lastSelectedObject = null;

                return _lastSelectedObject;
            }
            set
            {
                if (!value)
                {
                    _lastSelectedObject = null;
                    return;
                }

                if (value == _lastSelectedObject) return;

                _lastSelectedObject = value;
                value.Select();
                uiChannel.RaiseEvent(UIEvents.FocusElementChange.Initializer(value));
            }
        }

        private bool _isFocusNeeded = false;

        private void Awake()
        {
            uiChannel.AddListener<UIStateChangeEndedEvent>(HandleUIStateChange);
            uiChannel.AddListener<SetUIInputEnableEvent>(HandleInputEnabled);
        }

        private void OnDestroy()
        {
            uiChannel.RemoveListener<UIStateChangeEndedEvent>(HandleUIStateChange);
            uiChannel.RemoveListener<SetUIInputEnableEvent>(HandleInputEnabled);
        }

        private void HandleInputEnabled(SetUIInputEnableEvent obj)
        {
            if (inputModule == null) return;
            eventSystem.enabled = obj.Enabled;
            inputModule.enabled = obj.Enabled;

            if (obj.Enabled && inputModule.submit.action != null && !inputModule.submit.action.enabled)
            {
                inputModule.submit.action.Enable();
            }
        }

        private void LateUpdate()
        {
            if (!_isFocusNeeded || _isFocusScheduled) return;
            _isFocusScheduled = true;
            FocusAtEndOfFrame().Forget();
        }

        private async UniTaskVoid FocusAtEndOfFrame()
        {
            try
            {
                await UniTask.WaitForEndOfFrame(this);
                if (!_isFocusNeeded || _selectableState == null || eventSystem == null) return;

                var currentSelectedGameObject = eventSystem.currentSelectedGameObject;
                var lastFocusedObject = LastFocusedObject;

                if (currentSelectedGameObject != null && !currentSelectedGameObject.activeInHierarchy)
                    currentSelectedGameObject = null;

                if (currentSelectedGameObject != null)
                {
                    if (!lastFocusedObject || currentSelectedGameObject != lastFocusedObject.gameObject)
                        LastFocusedObject = currentSelectedGameObject.GetComponent<Selectable>();
                }

                if (currentSelectedGameObject == null || !LastFocusedObject)
                {
                    var defaultFocusable = _selectableState.DefaultFocusable;
                    if (defaultFocusable != null && defaultFocusable.gameObject.activeInHierarchy)
                        LastFocusedObject = defaultFocusable;
                }

                if (LastFocusedObject)
                    LastFocusedObject.Select();
            }
            finally
            {
                _isFocusScheduled = false;
            }
        }

        private void HandleUIStateChange(UIStateChangeEndedEvent obj)
        {
            if (obj.NewState is ISelectableState focusableState)
            {
                _isFocusNeeded = true;
                _selectableState = focusableState;

                var defaultFocusable = focusableState.DefaultFocusable;
                if (defaultFocusable != null && defaultFocusable.gameObject.activeInHierarchy)
                {
                    defaultFocusable.Select();
                    LastFocusedObject = defaultFocusable;
                }
                else
                {
                    LastFocusedObject = null;
                }
            }
            else
            {
                if (eventSystem != null)
                    eventSystem.SetSelectedGameObject(null);
                LastFocusedObject = null;
                _isFocusNeeded = false;
            }
        }
    }
}
