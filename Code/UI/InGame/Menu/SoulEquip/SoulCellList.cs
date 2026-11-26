using System;
using System.Collections.Generic;
using Code.Souls.Core;
using Code.UI.InGame.CustomElements.Navigation;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulCellList : MonoBehaviour, IUIBindable
    {
        [SerializeField] private SoulCell[] soulCells;
        [SerializeField] private CustomRadialSlotList slotList;
        [SerializeField] private SoulType targetType;

        [SerializeField] private SoulType oppositeType;

        // [SerializeField] private SoulSummary targetSummary;
        public Enum BindKey => SoulUIProperty.CurrentSoulSlot;

        private SoulCell _currentSoulCell;

        private List<SoulDataSO> _soulDatas = new();
        private List<SoulDataSO> _newSouls = new();
        private SoulDataSO _equippedSoul;

        private int _focusIndex;
        private ElementType _disabledElement;

        private bool _needUpdate;

        public Selectable DefaultFocus
        {
            get
            {
                if (!IsActive) return null;
                var res = _currentSoulCell;
                if (res == null || res.TargetData == null)
                {
                    if (!TryGetCenterCell(out res) || res.TargetData == null)
                        return null;
                }

                res.Initialize();
                return res.PointerHandler;
            }
        }

        public bool IsActive => _soulDatas.Count > 0;

        public Action<SoulDataSO> OnFocused;
        public Action<SoulDataSO> OnClick;

        public void Bind(object v)
        {
            if (v is not Dictionary<SoulType, EquippedSoulUIData> dict) return;
            if (dict.TryGetValue(oppositeType, out var opp))
            {
                _disabledElement = opp.TargetSoul.elementType;
                _needUpdate = true;
            }

            if (!dict.TryGetValue(targetType, out var newEquipData)) return;
            var newEquip = newEquipData.TargetSoul;
            if (newEquip == _equippedSoul) return;

            _equippedSoul = newEquip;

            _currentSoulCell?.SetEquip(false);
            var idx = _soulDatas.IndexOf(_equippedSoul);
            _focusIndex = idx >= 0 ? idx : 0;

            Realign();

            if (!TryGetCenterCell(out _currentSoulCell)) return;
            _currentSoulCell.SetEquip(true);
        }

        public void Initialize()
        {
            foreach (var cell in soulCells)
            {
                cell.OnFocused += HandleCellFocus;
                cell.OnClick += HandleCellClick;
            }

            slotList.OnRealign += HandleRealign;
            slotList.UpdateNavigationWithoutNotification();
        }

        private void OnEnable()
        {
            Realign();
        }

        private void OnDestroy()
        {
            slotList.OnRealign -= HandleRealign;

            foreach (var cell in soulCells)
            {
                cell.OnFocused -= HandleCellFocus;
                cell.OnClick -= HandleCellClick;
            }
        }

        private void LateUpdate()
        {
            if (!_needUpdate) return;
            Realign();
            _needUpdate = false;
        }

        private void Realign()
        {
            // Debug.Log($"Realign for {targetType} soul list");
            if (slotList == null || soulCells == null || soulCells.Length == 0)
                return;

            var align = slotList.Align;
            if (align == null || align.Count == 0)
                return;

            // The center is configured in the prefab, while Align is built from
            // the slots found at runtime. Keep a bad prefab/hierarchy setup from
            // indexing outside either collection.
            var center = Mathf.Clamp(slotList.CenterIdx, 0, align.Count - 1);
            var slotCount = Mathf.Min(align.Count, soulCells.Length);
            for (int i = 0; i < slotCount; i++)
            {
                var cellIndex = align[i];
                if (cellIndex < 0 || cellIndex >= soulCells.Length || soulCells[cellIndex] == null)
                {
                    // Debug.Log($"what");
                    continue;
                }

                var distance = i - center;
                var idx = _focusIndex + distance;
                if (slotList.InversedChildren) idx = (_focusIndex - distance + align.Count) % align.Count;
                if (idx < 0 || idx >= _soulDatas.Count)
                {
                    // Debug.Log($"Setting empty for {soulCells[cellIndex]}");
                    soulCells[cellIndex].SetEmpty(true);
                    continue;
                }

                var targetData = _soulDatas[idx];
                var targetCell = soulCells[cellIndex];

                targetCell.SetNext(Mathf.Abs(distance) == 1);

                targetCell.SetEmpty(false);
                targetCell.SetTargetData(targetData);
                targetCell.PointerHandler.SetCanBePressed(targetData.elementType != _disabledElement);
                targetCell.SetNew(_newSouls.Contains(targetData));
                targetCell.SetEquip(targetData == _equippedSoul);
            }

            // if (TryGetCenterCell(out _currentSoulCell))
            //     targetSummary?.SetSoul(_currentSoulCell.TargetData);
        }

        private bool TryGetCenterCell(out SoulCell cell)
        {
            cell = null;
            if (slotList == null || soulCells == null || soulCells.Length == 0)
                return false;

            var align = slotList.Align;
            if (align == null || align.Count == 0)
                return false;

            var center = Mathf.Clamp(slotList.CenterIdx, 0, align.Count - 1);
            var cellIndex = align[center];
            if (cellIndex < 0 || cellIndex >= soulCells.Length)
                return false;

            cell = soulCells[cellIndex];
            return cell != null;
        }

        private void HandleRealign() => _needUpdate = true;

        private void HandleCellFocus(SoulDataSO obj)
        {
            OnFocused?.Invoke(obj);

            if (_newSouls.Contains(obj))
                _newSouls.Remove(obj);

            if (!_soulDatas.Contains(obj)) return;
            var idx = _soulDatas.IndexOf(obj);
            _focusIndex = idx >= 0 ? idx : 0;

            _needUpdate = true;
        }

        private void HandleCellClick(SoulDataSO obj)
        {
            OnClick?.Invoke(obj);
        }

        public void SetSoulDatas(List<SoulDataSO> soulDatas)
        {
            // Debug.Log($"set {targetType}'s data");
            soulDatas ??= new List<SoulDataSO>();
            foreach (var sd in soulDatas)
            {
                if (!_soulDatas.Contains(sd))
                    _newSouls.Add(sd);
            }

            _soulDatas = soulDatas;
            Realign();
            _needUpdate = true;
            //
            // if (slotList != null && slotList.Align != null && slotList.Align.Count > 0)
            // {
            //     Realign();
            //     _needUpdate = false;
            // }
        }

        public void RemoveAllNext()
        {
            foreach (var sc in soulCells)
            {
                sc.SetNext(false);
            }
        }
    }
}