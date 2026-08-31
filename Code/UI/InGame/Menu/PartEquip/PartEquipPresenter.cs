using Code.Parts;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;

namespace Code.UI.InGame.Menu.PartEquip
{
    public class PartEquipPresenter : PresenterBase<PartModel, PartEquipView>
    {
        private PartUIProperty _changingProperty;
        private int _changingIdx;
        private PartDataSO _selectedPart;

        public override async UniTask Initialize(ModelBase m)
        {
            await base.Initialize(m);
            
            view.OnSlotClick += HandleSlotClick;
            view.OnItemClick += HandleItemClick;
            view.OnItemFocused += HandleItemFocus;
        }

        private void HandleItemClick(PartDataSO obj)
        {
            if (_changingProperty == PartUIProperty.None || _changingIdx == -1)
            {
                _selectedPart = obj;
                view.FocusSlot(PartUIProperty.GodParts);
            }
            else
            {
                Equip(obj, _changingIdx, _changingProperty);
                view.FocusSlot(_changingProperty, _changingIdx);
            }
        }

        private void HandleItemFocus(PartDataSO obj)
        {
            model.FocusedPart = obj;
        }

        private void HandleSlotClick(int idx, PartUIProperty property)
        {
            var slots = model.GetProperty<PartDataSO[]>(property);
            if (idx < 0 || idx >= slots.Length) return;

            if (_selectedPart != null)
            {
                Equip(_selectedPart, idx, property);
                return;
            }

            if (slots[idx] == null)
            {
                _changingProperty = property;
                _changingIdx = idx;
                view.FocusPartItemList();
            }
            else
            {
                _changingProperty = PartUIProperty.None;
                _changingIdx = -1;
                view.FocusPartItemList(slots[idx]);
            }
        }

        private void Equip(PartDataSO part, int idx, PartUIProperty property)
        {
            model.SetParts(property, part, idx);
            _selectedPart = null;
            _changingProperty = PartUIProperty.None;
            _changingIdx = -1;
        }
    }
}