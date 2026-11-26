using Code.Interactable.Destructibles;
using UnityEngine;

namespace Code.Collectibles.CollectableItems
{
    public class FireEnergyCollectItem : DropCollectItem
    {
        [SerializeField] private int addEnergyAmount;
        private FireChallengeBarrel _targetBarrel;
        
        public override void StartCollecting(Transform collectorTrm)
        {
            if (!_canCollect) return;
            if (!collectorTrm.TryGetComponent(out _targetBarrel)) return;
            
            base.StartCollecting(collectorTrm);
        }
        
        public override void CollectComplete()
        {
            _targetBarrel?.AddEnergy(addEnergyAmount);
            _myPool.Push(this);
        }
    }
}
