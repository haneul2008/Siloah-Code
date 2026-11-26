using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Code.UI.InGame
{
    public class UISectionGroup<TEnum> : MonoBehaviour where TEnum : Enum
    {
        [Serializable]
        public class UISectionItem
        {
            public TEnum Key;
            public UISection Value;
        }

        [SerializeField] private List<UISectionItem> items;

        public List<UISectionItem> Items => items;

        private TEnum _previousKey;
        private TEnum _currentKey;
        private UISection _currentSection;
        private bool _isChanging;
        private PointerHandler[] _sectionPointerHandlers;

        protected Dictionary<TEnum, UISection> _sections;
        
        public Selectable DefaultFocusable
        {
            get
            {
                if(items == null ||  items.Count == 0) return null;
                return items[0].Value.FirstSelectable;
            }
        }

        public Action<TEnum> OnDisableSection;
        private void Awake()
        {
            _sections = items.ToDictionary(x => x.Key, x => x.Value);
            _sectionPointerHandlers = GetComponentsInChildren<PointerHandler>(true);
        }
        public void SetSection(TEnum sectionType)
        {
            SetSectionAsync(sectionType).Forget();
        }

        public TEnum GetSection()
        {
            return _currentKey;
        }
        public async UniTask SetSectionAsync(TEnum sectionType)
        {
            if (_isChanging) return;
            if (!_sections.TryGetValue(sectionType, out var nextSection)) return;

            _isChanging = true;
            try
            {
                SetMovementInputBlocked(true);

                ChangeState(sectionType);
                DeactivateCurrentSection(_currentKey);
                await nextSection.SetFocus(true);
                _currentSection = nextSection;
                if (!Equals(_currentKey, sectionType))
                {
                    _previousKey = _currentKey;
                    _currentKey = sectionType;
                }
            }
            finally
            {
                SetMovementInputBlocked(false);
                _isChanging = false;
            }
        }

        private void SetMovementInputBlocked(bool blocked)
        {
            if (_sectionPointerHandlers == null) return;
            foreach (var pointerHandler in _sectionPointerHandlers)
            {
                if (pointerHandler != null)
                    pointerHandler.SetMovementInputBlocked(blocked);
            }
        }

        protected virtual void ChangeState(TEnum sectionType)
        {
        }

        protected virtual void DeactivateCurrentSection(TEnum prevKey)
        {
            if (!_sections.TryGetValue(prevKey, out var section) || section == null) return;

            OnDisableSection?.Invoke(prevKey);
            section.SetFocus(false).Forget();
        }
    }
}
