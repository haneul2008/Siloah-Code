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
        [SerializeField] private SoulSummary targetSummary;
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
                if (_currentSoulCell == null) res = soulCells[0];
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

            Debug.Log($"Equip data : {newEquip}");
            
            _equippedSoul = newEquip;

            _currentSoulCell?.SetEquip(false);
            var idx = _soulDatas.IndexOf(_equippedSoul);
            _focusIndex = idx >= 0 ? idx : 0;

            Realign();

            var align = slotList.Align;
            var center = slotList.CenterIdx;
            _currentSoulCell = soulCells[align[center]];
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
            var align = slotList.Align;
            var center = slotList.CenterIdx;
            for (int i = 0; i < align.Count; i++)
            {
                var distance = i - center;
                var idx = _focusIndex + distance;
                if (slotList.InversedChildren) idx = (_focusIndex - distance + align.Count) % align.Count;
                if (idx < 0 || idx >= _soulDatas.Count)
                {
                    soulCells[align[i]].SetEmpty(true);
                    continue;
                }

                var targetData = _soulDatas[idx];
                var targetCell = soulCells[align[i]];

                // Debug.Log($"Current soul cell for {targetData} : {targetCell} on index {i}, distance {distance}," +
                //           $"idx {idx}, focusIndex {_focusIndex}");

                targetCell.SetEmpty(false);
                targetCell.SetTargetData(targetData);
                targetCell.PointerHandler.SetCanBePressed(targetData.elementType != _disabledElement);
                targetCell.SetNew(_newSouls.Contains(targetData));
                targetCell.SetEquip(targetData == _equippedSoul);
            }

            _currentSoulCell = soulCells[align[center]];
            targetSummary.SetSoul(_currentSoulCell.TargetData);
            // Debug.Log($"Current soul cell for {name} : {_currentSoulCell}");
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
            foreach (var sd in soulDatas)
            {
                if (!_soulDatas.Contains(sd))
                    _newSouls.Add(sd);
            }

            _soulDatas = soulDatas;
            _needUpdate = true;
            // Realign();
        }
    }
}