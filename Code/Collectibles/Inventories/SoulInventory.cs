using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.EventSystem;
using Code.SaveSystem;
using Code.SaveSystem.SaveableData;
using Code.Skills.Core;
using Code.Souls.Core;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Collectibles.Inventories
{
    [Provide(typeof(SoulInventory))]
    public class SoulInventory : MonoBehaviour, IInventory<SoulDataSO>
    {
        [Inject] private SaveManager _saveManager;

        public event Action<SoulDataSO> OnGetSoulEvent;
        public UnityEvent<SoulDataSO> OnSoulAcquired = new();
        
        [SerializeField] private GameEventChannelSO soulChannel;
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private SoulDataListSO soulList;
        [SerializeField] private SaveableSO<UnlockSoulInfoWrapperData> unlockSoulSaveData;

        public IEnumerable<SoulDataSO> Items => _skillActivePairs.Keys;
        private Dictionary<SoulDataSO, bool> _skillActivePairs;
        
        private void Awake()
        {
            _skillActivePairs = soulList.values.ToDictionary(data => data, _ => false);
            skillChannel.AddListener<SoulActiveEvent>(HandleSkillActive);
            unlockSoulSaveData.OnDataSave += HandleUnlockSoulSave;
            unlockSoulSaveData.OnDataLoaded += HandleUnlockSoulLoaded;
        }

        private void OnDestroy()
        {
            skillChannel.RemoveListener<SoulActiveEvent>(HandleSkillActive);
            unlockSoulSaveData.OnDataSave -= HandleUnlockSoulSave;
            unlockSoulSaveData.OnDataLoaded -= HandleUnlockSoulLoaded;
        }

        private void HandleSkillActive(SoulActiveEvent evt)
        {
            SoulDataSO soulData = evt.targetSoul;
            if(_skillActivePairs.ContainsKey(soulData) == false || _skillActivePairs[soulData] == evt.isActive) 
                return;
            
            DisableUltimateSkill(soulData);
            _skillActivePairs[soulData] = evt.isActive;

            if (evt.isActive)
            {
                soulChannel.RaiseEvent(SoulEvents.SoulGainEvent.Initializer(soulData));
                OnGetSoulEvent?.Invoke(soulData);
                OnSoulAcquired?.Invoke(soulData);
            }
        }

        private void DisableUltimateSkill(SoulDataSO soulData)
        {
            foreach (SkillKeyMatchData match in soulData.skills)
            {
                if (match.keyType == SkillKeyType.ULTIMATE_SKILL)
                    match.skillData = null;
            }
        }

        private void HandleUnlockSoulSave()
        {
            List<UnlockSoulInfo> infoList = _skillActivePairs
                .Select(pair => new UnlockSoulInfo(pair.Key.ID, pair.Value))
                .ToList();
            
            unlockSoulSaveData.data.unlockInfoList = infoList;
        }
        
        private void HandleUnlockSoulLoaded(UnlockSoulInfoWrapperData data)
        {
            if (data.unlockInfoList == null) return;
            
            if(data.unlockInfoList.Count == 0)
            {
                _skillActivePairs = soulList.values
                    .ToDictionary(d => d, _ => false);
                return;
            }
            
            _skillActivePairs = new Dictionary<SoulDataSO, bool>();

            foreach (var info in data.unlockInfoList)
            {
                if (info == null || string.IsNullOrEmpty(info.soulData)) continue;
                _skillActivePairs.Add(_saveManager.GetAsset<SoulDataSO>(info.soulData), info.isUnlocked);
            }
        }
        
        public bool IsActive(SoulDataSO skillData) => _skillActivePairs[skillData];

        public bool Has(SoulDataSO item) => _skillActivePairs.GetValueOrDefault(item);
    }
}
