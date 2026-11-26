using System;
using System.Collections.Generic;
using System.Linq;
using Code.Parts;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.UIStateMachine;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.PartEquip
{
    public class PartEquipView : ViewBase, ISubUIState, ISelectableState
    {
        [field: SerializeField] public Selectable DefaultFocusable { get; set; }
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;

        [Header("Element")] [SerializeField] private PartSlotList godPartSlotLists;
        [SerializeField] private PartSlotList devilPartSlotLists;
        [SerializeField] private PartCellList partCellList;

        private Dictionary<PartUIProperty, PartSlotList> _slotLists = new();

        public UIStateType StateType => UIStateType.PartEquip;
        public GameObject GameObject => this ? gameObject : null;
        public Action<PartDataSO> OnItemFocused;
        public Action<PartDataSO> OnItemClick;
        public Action<int, PartUIProperty> OnSlotClick;

        protected override List<IUIBindable> InitializeBindables()
        {
            var bindables = base.InitializeBindables();

            bindables.Add(godPartSlotLists);
            bindables.Add(devilPartSlotLists);

            godPartSlotLists.OnClick += HandleSlotClicked;
            devilPartSlotLists.OnClick += HandleSlotClicked;

            bindables.Add(partCellList);
            partCellList.OnFocused += HandleItemFocused;
            partCellList.OnClick += HandleItemClicked;

            return bindables;
        }

        private void OnDestroy()
        {
            godPartSlotLists.OnClick -= HandleSlotClicked;
            devilPartSlotLists.OnClick -= HandleSlotClicked;
            
            partCellList.OnFocused -= HandleItemFocused;
            partCellList.OnClick -= HandleItemClicked;
        }

        public async UniTask OnEnter()
        {
            canvas.enabled = true;
            await element.RemoveState(UIStringKeys.HideKey);
        }

        public async UniTask OnExit()
        {
            await element.AddState(UIStringKeys.HideKey);
            canvas.enabled = false;
        }

        protected override void HandleBinding(Enum key, object value)
        {
            base.HandleBinding(key, value);
            if (value is not PartDataSO[] parts) return;
            if (Equals(key, PartUIProperty.GodParts))
                partCellList.GodEquipItems(parts);
            if (Equals(key, PartUIProperty.DevilParts))
                partCellList.DevilEquipItems(parts);
        }

        public void FocusPartItemList() => partCellList.FocusDefaultItem();
        public void FocusPartItemList(PartDataSO part) => partCellList.FocusItem(part);

        public void FocusSlot(PartUIProperty targetSlots, int idx = 0)
        {
            if(targetSlots == PartUIProperty.GodParts) godPartSlotLists.FocusSlot(idx);
            if(targetSlots == PartUIProperty.DevilParts) devilPartSlotLists.FocusSlot(idx);
        }

        public void SetListSelectable()
        {
            
        }

        private void HandleItemFocused(PartDataSO obj) => OnItemFocused?.Invoke(obj);

        private void HandleItemClicked(PartDataSO obj) => OnItemClick?.Invoke(obj);

        private void HandleSlotClicked(int obj, PartUIProperty key) => OnSlotClick?.Invoke(obj, key);
    }
}
