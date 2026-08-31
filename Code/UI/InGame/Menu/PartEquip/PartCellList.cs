using System;
using System.Collections.Generic;
using System.Linq;
using Code.Parts;
using Code.UI.InGame.CustomElements.Navigation;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;

namespace Code.UI.InGame.Menu.PartEquip
{
    public class PartCellList : MonoBehaviour, IUIBindable
    {
        [SerializeField] private CustomSlotList slotList;
        [SerializeField] private Transform listRoot;
        [SerializeField] private GameObject partItemPrefab;

        private Dictionary<PartDataSO, PartCell> _partItems = new Dictionary<PartDataSO, PartCell>();
        private List<PartCell> _godEquippedParts = new List<PartCell>();
        private List<PartCell> _devilEquippedParts = new List<PartCell>();

        public Enum BindKey => PartUIProperty.OwningParts;

        public Action<PartDataSO> OnFocused;
        public Action<PartDataSO> OnClick;

        public void Bind(object v)
        {
            if (v is not List<PartDataSO> value) return;

            foreach (var data in value)
            {
                if (_partItems.ContainsKey(data)) continue;

                var newPrefab = Instantiate(partItemPrefab, listRoot);
                var newItem = newPrefab.GetComponent<PartCell>();
                _partItems.Add(data, newItem);

                slotList.AddedChild(newPrefab);

                newItem.SetTargetData(data);
                newItem.SetNew();

                newItem.OnFocused += HandleFocused;
                newItem.OnClick += HandleClick;
            }
        }

        public void Initialize() { }

        private void HandleFocused(PartDataSO obj)
        {
            OnFocused?.Invoke(obj);
        }

        private void HandleClick(PartDataSO obj)
        {
            OnClick?.Invoke(obj);
        }

        public void FocusDefaultItem()
        {
            if (!slotList.IsActive || slotList.DefaultSlot == null) return;
            slotList.DefaultSlot.PointerHandler.Select();
        }

        public void FocusItem(PartDataSO part)
        {
            _partItems[part].PointerHandler.Select();
        }

        public void DevilEquipItems(PartDataSO[] parts) =>
            EquipItems(parts, _devilEquippedParts, PartUIProperty.DevilParts);
        public void GodEquipItems(PartDataSO[] parts) =>
            EquipItems(parts, _godEquippedParts, PartUIProperty.GodParts);

        private void EquipItems(PartDataSO[] parts, List<PartCell> equippedParts, PartUIProperty type)
        {
            foreach (var part in parts)
            {
                if (part == null) continue;
                if (!_partItems.TryGetValue(part, out var item)) continue;
                if (equippedParts.Contains(item)) continue;
                item.SetEquip(true);
                item.SetType(type);
            }

            var notEquip = equippedParts.Where(x => !parts.Contains(x.TargetData));
            foreach (var item in notEquip)
            {
                item.SetEquip(false);
                equippedParts.Remove(item);
            }
        }
    }
}