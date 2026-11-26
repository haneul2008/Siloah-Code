using Code.Collectibles.CollectableItems;
using EventSystem;
using UnityEngine;

namespace Code.ManaSystem
{
    public class AddManaCollectItem : DropCollectItem
    {
        [SerializeField] private int addManaAmount;
        [SerializeField] private GameEventChannelSO playerChannel;

        public override void CollectComplete()
        {
            var evt = PlayerEvents.PlayerAddManaEvent.Initializer(addManaAmount);
            playerChannel.RaiseEvent(evt);
            
            _myPool.Push(this);
        }
    }
}