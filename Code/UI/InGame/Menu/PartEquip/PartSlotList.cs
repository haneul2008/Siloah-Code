using System;
using Code.Parts;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;

namespace Code.UI.InGame.Menu.PartEquip
{
    public class PartSlotList : MonoBehaviour, IUIBindable
    {
        [SerializeField] private PartSlot[] slots;
        [SerializeField] private PartUIProperty bindKey;
        public Enum BindKey => bindKey;

        public Action<int, PartUIProperty> OnClick;


        public void Initialize()
        {
            foreach (var slot in slots)
                slot.OnClick += HandleClick;
        }

        private void OnDestroy()
        {
            foreach (var slot in slots)
                slot.OnClick -= HandleClick;
        }

        private void HandleClick(int obj)
        {
            OnClick?.Invoke(obj, bindKey);
        }

        public void Bind(object v)
        {
            if (slots == null) return;
            if (v is not PartDataSO[] partList) return;
            for (var i = 0; i < slots.Length; i++)
            {
                var slot = slots[i];
                if (i < partList.Length)
                {
                    slot.SetItem(!partList[i] ? null : partList[i].Icon, i);
                }
                else
                {
                    slots[i].SetLocked(true);
                }
            }
        }

        public void FocusSlot(int slotIndex = 0)
        {
            slots[slotIndex].PointerHandler.Select();
        }
    }
}