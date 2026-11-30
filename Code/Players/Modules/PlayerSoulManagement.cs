using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Modules;
using Code.SaveSystem;
using Code.SaveSystem.SaveableData;
using Code.Skills.Core;
using Code.Souls.Core;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Players.Modules
{
    public class PlayerSoulManagement : MonoBehaviour, IModule, IAfterInitModule, ISoulTypeSettable
    {
        [Inject] private SaveManager _saveManager;

        public UnityEvent OnActiveSoulChangedEvent;
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private SaveableSO<EquipSoulSaveData> equipSoulSaveData;
        [Inject] private SkillCombinationManagerSO combinationManager;

        public SoulType CurrentSoulType { get; private set; }
        public SoulDataSO CurrentActiveSoul => _slotDict.GetValueOrDefault(CurrentSoulType);
        public SkillDataSO CurrentUltimateSkill { get; private set; }

        private Dictionary<SoulType, SoulDataSO> _slotDict;

        public void Initialize(ModuleOwner owner)
        {
            _slotDict = new Dictionary<SoulType, SoulDataSO>();
        }

        public void AfterInitialize()
        {
            for (int i = 0; i < (int)SoulType.END; i++)
            {
                _slotDict.Add((SoulType)i, null);
            }

            skillChannel.AddListener<PlayerSoulEquipEvent>(HandleSoulEquip);

            equipSoulSaveData.OnDataSave += HandleEquipSoulSave;
            equipSoulSaveData.OnDataLoaded += HandleEquipSoulLoaded;
        }

        private void OnDestroy()
        {
            equipSoulSaveData.OnDataSave -= HandleEquipSoulSave;
            equipSoulSaveData.OnDataLoaded -= HandleEquipSoulLoaded;
            skillChannel.RemoveListener<PlayerSoulEquipEvent>(HandleSoulEquip);
        }

        private void HandleSoulEquip(PlayerSoulEquipEvent evt)
        {
            EquipSoul(evt.targetType, evt.targetSoul);
        }

        private void HandleEquipSoulSave()
        {
            equipSoulSaveData.data.devilData = _slotDict.GetValueOrDefault(SoulType.DEVIL)?.ID;
            equipSoulSaveData.data.godData = _slotDict.GetValueOrDefault(SoulType.GOD)?.ID;
            equipSoulSaveData.data.inUseSoulType = CurrentSoulType;
        }

        private void HandleEquipSoulLoaded(EquipSoulSaveData data)
        {
            EquipSoul(SoulType.GOD, _saveManager.GetAsset<SoulDataSO>(data.godData));
            EquipSoul(SoulType.DEVIL, _saveManager.GetAsset<SoulDataSO>(data.devilData));

            if (CurrentSoulType != data.inUseSoulType)
                ChangeSlot();
        }

        private void EquipSoul(SoulType type, SoulDataSO soul)
        {
            _slotDict[type] = soul;

            RefreshUltimateSkill();

            if (CurrentSoulType == SoulType.NONE)
                CurrentSoulType = type;

            if (CurrentActiveSoul == null) return;
            ActiveSkill(CurrentActiveSoul);
        }

        public void ChangeSlot()
        {
            var tempSlot = CurrentSoulType == SoulType.GOD ? SoulType.DEVIL : SoulType.GOD;

            if (!CanChangeSlot())
                return;

            CurrentSoulType = tempSlot;

            ActiveSkill(CurrentActiveSoul, true);
        }

        public bool CanChangeSlot()
        {
            var tempSlot = CurrentSoulType == SoulType.GOD ? SoulType.DEVIL : SoulType.GOD;

            return _slotDict.TryGetValue(tempSlot, out SoulDataSO soul)
                   && soul != null
                   && CurrentSoulType != tempSlot;
        }

        private void RefreshUltimateSkill()
        {
            SoulDataSO first = _slotDict.GetValueOrDefault(SoulType.GOD);
            SoulDataSO second = _slotDict.GetValueOrDefault(SoulType.DEVIL);

            if (first == null || second == null)
            {
                CurrentUltimateSkill = null;
                return;
            }

            CurrentUltimateSkill = combinationManager.GetUltBySouls(first, second);
        }

        private SkillKeyMatchData[] CreateCurrentSkillMatches(SoulDataSO soul)
        {
            if (soul == null) return null;

            SkillKeyMatchData[] matches = new SkillKeyMatchData[soul.skills.Length];
            for (int i = 0; i < soul.skills.Length; i++)
            {
                SkillKeyMatchData original = soul.skills[i];
                SkillKeyType keyType = original.keyType;
                matches[i] = new SkillKeyMatchData
                {
                    keyType = keyType,
                    skillData = keyType == SkillKeyType.ULTIMATE_SKILL
                        ? CurrentUltimateSkill
                        : original.skillData
                };
            }

            return matches;
        }

        private void ActiveSkill(SoulDataSO soul, bool isSwitch = false)
        {
            var changeEvt =
                SkillEvents.PlayerSoulChangeEvent.Initializer(soul, CreateCurrentSkillMatches(soul), isSwitch);
            skillChannel.RaiseEvent(changeEvt);

            OnActiveSoulChangedEvent?.Invoke();
        }

        public SoulDataSO GetEquipSoul(SoulType type) => _slotDict.GetValueOrDefault(type);
    }
}
