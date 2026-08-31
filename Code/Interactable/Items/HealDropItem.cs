using Code.Combat;
using Code.Modules;
using UnityEngine;

namespace Code.Interactable.Items
{
    public class HealDropItem : DropItem
    {
        [SerializeField] protected int healAmount;
        
        public override void CollectComplete()
        {
            if (_interactedOwner == null) return;
            var owner = _interactedOwner.GetComponent<ModuleOwner>();
            if (owner == null) return;
            
            var health = owner.GetModule<HealthModule>();
            if (health != null)
            {
                health.AddHealth(healAmount);
            }
            
            _myPool.Push(this);
        }
    }
}