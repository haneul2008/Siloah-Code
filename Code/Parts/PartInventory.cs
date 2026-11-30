using System;
using System.Collections.Generic;
using System.Linq;
using Code.Collectibles.Inventories;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Parts
{
    [Provide(typeof(PartInventory))]
    public class PartInventory : MonoBehaviour, IInventory<PartDataSO>
    {
        public event Action<PartDataSO> OnGetPartEvent;
        
        [SerializeField] private GameEventChannelSO skillChannel;
        [SerializeField] private PartDataListSO partList;

        public IEnumerable<PartDataSO> Items => _partActivePairs.Keys;
        private Dictionary<PartDataSO, bool> _partActivePairs;
        
        private void Awake()
        {
            _partActivePairs = partList.values.ToDictionary(data => data, _ => false);
            skillChannel.AddListener<PartActiveEvent>(HandlePartActive);
        }

        private void OnDestroy()
        {
            skillChannel.RemoveListener<PartActiveEvent>(HandlePartActive);
        }

        private void HandlePartActive(PartActiveEvent evt)
        {
            PartDataSO soulData = evt.partData;
            if(_partActivePairs.ContainsKey(soulData) == false || _partActivePairs[soulData] == evt.isActive) return;

            _partActivePairs[soulData] = evt.isActive;
            
            if(evt.isActive)
                OnGetPartEvent?.Invoke(soulData);
        }
        
        public bool IsActive(PartDataSO skillData) => _partActivePairs[skillData];

        public bool Has(PartDataSO item) => _partActivePairs.GetValueOrDefault(item);
    }
}