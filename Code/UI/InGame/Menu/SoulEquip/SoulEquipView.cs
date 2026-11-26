using System;
using System.Collections.Generic;
using Code.Skills.Core;
using Code.Souls.Core;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulEquipView : ViewBase, ISubUIState, ISelectableState
    {
        [Header("UI Styles")] [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement canvasElement;
        [SerializeField] private SoulList soulList;
        [SerializeField] private SoulDescs soulDescs;
        [SerializeField] private EquipText equipText;
        [SerializeField] private SoulEquipSectionGroup soulEquipSectionGroup;

        public UIStateType StateType => UIStateType.SoulEquip;
        public bool IsOpen => canvas.enabled;
        public GameObject GameObject => this ? gameObject : null;

        public Action<SoulDataSO> OnSoulFocused;
        public Action<SoulDataSO> OnSoulClick;
        public Action OnOpened;

        private SoulType _currentSoulType;

        public Selectable DefaultFocusable => soulEquipSectionGroup.DefaultFocusable;

        protected override List<IUIBindable> InitializeBindables()
        {
            var result = base.InitializeBindables();
            result.Add(soulList);
            soulList.OnFocused += HandleSoulFocused;
            soulList.OnClick += HandleSoulClick;
            result.AddRange(soulList.GetListBindable());
            result.Add(soulDescs);
            result.Add(equipText);
            return result;
        }

        private void OnDestroy()
        {
            soulList.OnFocused -= HandleSoulFocused;
            soulList.OnClick -= HandleSoulClick;
        }

        private void HandleSoulFocused(SoulDataSO obj)
        {
            OnSoulFocused?.Invoke(obj);
            if (obj != null && _currentSoulType == obj.soulType) return;
            _currentSoulType = obj.soulType;
            if (_currentSoulType == SoulType.GOD)
                soulEquipSectionGroup.SetSection(SoulEquipSectionType.God);
            else
                soulEquipSectionGroup.SetSection(SoulEquipSectionType.Devil);
        }

        private void HandleSoulClick(SoulDataSO obj) => OnSoulClick?.Invoke(obj);

        public async UniTask OnEnter()
        {
            canvas.enabled = true;
            soulEquipSectionGroup.SetDefaultSection();
            OnOpened?.Invoke();
            await canvasElement.RemoveState(UIStringKeys.HideKey);
        }

        public async UniTask OnExit()
        {
            await canvasElement.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }
    }
}