using System;
using System.Collections.Generic;
using System.Linq;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Code.UI.InGame.CustomElements
{
    [RequireComponent(typeof(UIViewElement))]
    public abstract class CustomDropdown<T> : TMP_Dropdown, IFocusable, IActivable where T : Enum
    {
        [Serializable]
        private class DropdownOption
        {
            public T option;
            public string text;
        }

        [SerializeField] private List<DropdownOption> items;
        private UIViewElement _viewElement;
        private bool _isExpanded;

        public Action<T> OnValueChanged;
        public Action Focused { get; set; }
        public Action<bool> Activated { get; set; }

        public T Value { get; protected set; }

        protected override void Awake()
        {
            base.Awake();
            _viewElement = GetComponent<UIViewElement>();
            if (items != null)
            {
                items.Sort((x, y) => x.option.CompareTo(y.option));
                ClearOptions();
                AddOptions(items.Select(option => option.text).ToList());
            }

            onValueChanged.AddListener(HandleValueChanged);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            onValueChanged.RemoveListener(HandleValueChanged);
        }

        private void HandleValueChanged(int idx)
        {
            if (idx < 0 || idx >= items.Count)
                return;

            Value = items[idx].option;
            OnValueChanged?.Invoke(items[idx].option);
        }

        public void SetSelectedWithoutNotify(T option)
        {
            if (items == null || items.Count == 0)
                return;

            var index = items.FindIndex(item => EqualityComparer<T>.Default.Equals(item.option, option));
            if (index < 0)
                return;

            Value = option;
            SetValueWithoutNotify(index);
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            Focused?.Invoke();
            _viewElement.AddState(UIStringKeys.FocusKey).Forget();
            _viewElement.PlayEffect(UIStringKeys.FocusKey).Forget();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            if (_isExpanded)
                return;

            _viewElement.RemoveState(UIStringKeys.FocusKey).Forget();
            _viewElement.PlayEffect(UIStringKeys.DefocusKey).Forget();
        }
        
        protected override GameObject CreateDropdownList(GameObject template)
        {
            _isExpanded = true;
            HandleExpand(true);
            _viewElement.AddState(UIStringKeys.FocusKey).Forget();
            _viewElement.PlayEffect(UIStringKeys.FocusKey).Forget();
            return base.CreateDropdownList(template);
        }

        protected override void DestroyDropdownList(GameObject dropdownList)
        {
            base.DestroyDropdownList(dropdownList);
            _isExpanded = false;
            HandleExpand(false);
            //
            // if (EventSystem.current?.currentSelectedGameObject != gameObject)
            //     viewElement.RemoveState(UIStringKeys.FocusKey).Forget();
        }

        public virtual void HandleExpand(bool expanded)
        {
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Activated?.Invoke(true);
        }
        
        protected override void OnDisable()
        {
            _isExpanded = false;
            if (_viewElement != null)
            {
                _viewElement?.RemoveState(UIStringKeys.FocusKey).Forget();
                _viewElement?.PlayEffect(UIStringKeys.DefocusKey).Forget();
            }
            Activated?.Invoke(false);

            base.OnDisable();
        }

    }
}
