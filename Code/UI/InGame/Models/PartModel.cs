using System.Collections.Generic;
using System.Linq;
using Code.Parts;
using Code.Souls.Core;
using Cysharp.Threading.Tasks;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.UI.InGame.Models
{
    public enum PartUIProperty
    {
        None = -1,
        OwningParts,
        GodParts,
        DevilParts,
        FocusedPart,
        UsableSlots
    }

    public class PartModel : ModelBase
    {
        [SerializeField] private GameEventChannelSO skillChannel;

#if UNITY_EDITOR
        [Header("Debug")] [SerializeField] private bool startWithAllParts;
#endif

        [Inject] private PartInventory _inventory;

        #region Properties

        public List<PartDataSO> OwningParts
        {
            get => GetProperty<List<PartDataSO>>(PartUIProperty.OwningParts);
            set => SetProperty(PartUIProperty.OwningParts, value);
        }

        public PartDataSO[] GodParts
        {
            get => GetProperty<PartDataSO[]>(PartUIProperty.GodParts);
            set => SetProperty(PartUIProperty.GodParts, value);
        }

        public PartDataSO[] DevilParts
        {
            get => GetProperty<PartDataSO[]>(PartUIProperty.DevilParts);
            set => SetProperty(PartUIProperty.DevilParts, value);
        }

        public PartDataSO FocusedPart
        {
            get => GetProperty<PartDataSO>(PartUIProperty.FocusedPart);
            set => SetProperty(PartUIProperty.FocusedPart, value);
        }

        public int UsableSlots
        {
            get => GetProperty<int>(PartUIProperty.UsableSlots);
            set => SetProperty(PartUIProperty.UsableSlots, value);
        }

        #endregion

        private Dictionary<PartUIProperty, SoulType> _typeLookup = new Dictionary<PartUIProperty, SoulType>()
        {
            { PartUIProperty.GodParts, SoulType.GOD },
            { PartUIProperty.DevilParts, SoulType.DEVIL }
        };

        protected override async void Initialize()
        {
            // PlayerSkillPartEquipEvent
            // PlayerSkillPartUnequipEvent
            // GetSkillPartEvent

            //TODO: 제대로 바꾸기
            UsableSlots = 1;
            OwningParts = new List<PartDataSO>();
            GodParts = new PartDataSO[UsableSlots];
            DevilParts = new PartDataSO[UsableSlots];

            if (_inventory != null)
                _inventory.OnGetPartEvent += HandleGetPart;

#if UNITY_EDITOR
            if (startWithAllParts && _inventory != null)
            {
                await UniTask.WaitUntil(() => _inventory.Items != null);
                OwningParts = _inventory.Items.ToList();
            }
#endif
        }

        private void HandleGetPart(PartDataSO data)
        {
            var newList = OwningParts;
            newList.Add(data);
            OwningParts = newList;
        }

        public PartDataSO[] GetParts(PartUIProperty type)
        {
            return type == PartUIProperty.GodParts ? GodParts : DevilParts;
        }

        public void SetParts(PartUIProperty type, PartDataSO[] parts) => SetProperty(type, parts);

        public void SetParts(PartUIProperty type, PartDataSO part, int idx)
        {
            var parts = GetParts(type);

            if (parts[idx] != null)
            {
                var unequip = parts[idx];
                skillChannel.RaiseEvent(SkillEvents.PlayerRemoveEquipPartEvent.Initializer(unequip, _typeLookup[type]));
            }

            skillChannel.RaiseEvent(SkillEvents.PlayerEquipPartEvent.Initializer(part, _typeLookup[type]));

            parts[idx] = part;
            SetProperty(type, parts);
        }
    }
}
