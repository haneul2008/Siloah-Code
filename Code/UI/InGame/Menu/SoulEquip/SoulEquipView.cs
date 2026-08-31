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
        [SerializeField] private SoulListSection soulListSection;
        [SerializeField] private SoulDescSection soulDescSection;
        [SerializeField] private SoulEquipSectionGroup soulEquipSectionGroup;
        
        public UIStateType StateType => UIStateType.SoulEquip;
        public bool IsOpen => canvas.enabled;
        public GameObject GameObject => gameObject;

        public Action<SoulDataSO> OnSoulFocused;
        public Action<SoulDataSO> OnSoulClick;
        public Action OnOpened;

        public Selectable DefaultFocusable => soulEquipSectionGroup.DefaultFocusable;
        protected override List<IUIBindable> InitializeBindables()
        {
            var result = base.InitializeBindables();
            result.Add(soulListSection);
            soulListSection.OnFocused += HandleSoulFocused;
            soulListSection.OnClick += HandleSoulClick;
            result.AddRange(soulListSection.GetListBindable());
            soulDescSection.OnCancel += HandleCancel;
            result.Add(soulDescSection);
            return result;
        }

        private void HandleCancel()
        {
            SetSection(SoulEquipSectionType.SoulList);
        }

        private void OnDestroy()
        {
            soulListSection.OnFocused -= HandleSoulFocused;
            soulListSection.OnClick -= HandleSoulClick;
            soulDescSection.OnCancel -= HandleCancel;
        }


        private void HandleSoulFocused(SoulDataSO obj) => OnSoulFocused?.Invoke(obj);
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

        public void SetSection(SoulEquipSectionType section) => soulEquipSectionGroup.SetSection(section);
        public SoulEquipSectionType GetSection() => soulEquipSectionGroup.GetSection();
    }
}
