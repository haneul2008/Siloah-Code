using System;
using System.Collections.Generic;
using System.Linq;
using Code.Entities;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.SaveSystem;
using Code.SaveSystem.SaveableData;
using Code.Souls.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Code.ManaSystem
{
    [Serializable]
    public class StartManaData
    {
        public SoulType type;
        public int amount;
    }
    
    public class ManaModule : MonoBehaviour, IModule, IAfterInitModule
    {
        public UnityEvent OnCollectMana;
        
        [SerializeField] private StatSO maxManaStatData;
        [SerializeField] private StatSO additionalManaGainPercentStatData;
        [SerializeField] private List<StartManaData> startManaDataList;

        [SerializeField] private SaveableSO<RemainManaInfoWrapperData> manaSaveData;
        
        public event Action<SoulType, int, int> OnManaValueChanged; //타입과 현재, 최대마나
        
        private Dictionary<SoulType, int> _soulManaDataDict;

        private int _maxManaValue;
        private float _additionalManaPercent;
        private EntityStatCompo _statCompo;
        private Entity _owner;

        public void Initialize(ModuleOwner owner)
        {
            _owner = owner as Entity;
            _soulManaDataDict = new Dictionary<SoulType, int>();
            _statCompo = owner.GetModule<EntityStatCompo>();

            Debug.Assert(_owner != null, $"owner is not entity: {owner.name}");
            Debug.Assert(_statCompo != null, $"stat compo not fount: {owner.name}");
        }

        public void AfterInitialize()
        {
            _maxManaValue = (int)_statCompo.SubscribeStat(maxManaStatData, HandleMaxManaValueChanged, 50);
            _additionalManaPercent = _statCompo.SubscribeStat(additionalManaGainPercentStatData,
                HandleAdditionalManaPercentChanged, 50);

            var tempStartManaDict = startManaDataList.ToDictionary(p => p.type, p => p.amount);
            
            for (int i = 0; i < (int)SoulType.END; i++)
            {
                var type = (SoulType)i;
                tempStartManaDict.TryGetValue(type, out int amount);
                
                _soulManaDataDict.Add(type, amount);
                SetSoulManaValue(type, amount);
            }

            _owner.OnDeadEvent.AddListener(HandleOwnerDead);
            
            manaSaveData.OnDataSave += HandleManaSave;
            manaSaveData.OnDataLoaded += HandleManaLoaded;
        }

        private void OnDestroy()
        {
            _statCompo.UnSubscribeStat(maxManaStatData, HandleMaxManaValueChanged);
            _statCompo.UnSubscribeStat(additionalManaGainPercentStatData, HandleAdditionalManaPercentChanged);
            
            _owner.OnDeadEvent.RemoveListener(HandleOwnerDead);
            
            manaSaveData.OnDataSave -= HandleManaSave;
            manaSaveData.OnDataLoaded -= HandleManaLoaded;
        }
        
        private void HandleManaLoaded(RemainManaInfoWrapperData data)
        {
            foreach (var info in data.remainManaInfos)
            {
                SetSoulManaValue(info.soulType, info.amount);
            }
        }

        private void HandleManaSave()
        {
            List<RemainManaInfo> infos = _soulManaDataDict
                .Select(p => new RemainManaInfo(p.Key, p.Value))
                .ToList();
            
            manaSaveData.data.remainManaInfos = infos;
        }
        
        private void HandleOwnerDead(Entity owner)
        {
            for (int i = 0; i < (int)SoulType.END; i++)
            {
                SoulType type = (SoulType)i;
                SetSoulManaValue(type, 0);
            }
        }

        private void HandleMaxManaValueChanged(StatSO stat, float currentValue, float previousValue)
        {
            _maxManaValue = (int)currentValue;
            
            for (int i = 0; i < (int)SoulType.END; i++)
            {
                SoulType type = (SoulType)i;
                SetSoulManaValue(type, GetSoulManaValue(type));
            }
        }

        private void HandleAdditionalManaPercentChanged(StatSO stat, float currentValue, float previousValue)
        {
            _additionalManaPercent = currentValue;
        }

        public void AddManaValue(SoulType type, int value)
        {
            int addValue = GetFinalAddedValue(value);
            int newValue = GetSoulManaValue(type) + addValue;

            SetSoulManaValue(type, newValue);
            
            OnCollectMana?.Invoke();
        }

        public void UsedManaValue(SoulType type, int value) 
            => SetSoulManaValue(type, GetSoulManaValue(type) - value);

        public int GetSoulManaValue(SoulType type) => _soulManaDataDict.GetValueOrDefault(type);

        public void SetSoulManaValue(SoulType type, int value)
        {
            if (!_soulManaDataDict.ContainsKey(type)) return;
            
            int totalValue = Mathf.Clamp(value, 0, _maxManaValue);
            _soulManaDataDict[type] = totalValue;
            OnManaValueChanged?.Invoke(type, totalValue, _maxManaValue);
        }

        //추가될 마나의 추가적으로 부여되는 마나를 계산한 값 반환
        private int GetFinalAddedValue(int value) => Mathf.RoundToInt(value * _additionalManaPercent);
    }
}