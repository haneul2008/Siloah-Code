using Code.Contexts.Combats;
using Code.Interactable.Obstacles;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Interactable.Destructibles
{
    public class FlameBarrel : Destructible
    {
        [SerializeField] private PoolManagerSO poolManager;
        [SerializeField] private PoolItemSO fireFieldItem;
        
        protected override void HandleDeathEvent(IDamageContext _)
        {
            var field = poolManager.Pop(fireFieldItem) as FireField;
            
            if (field != null)
            {
                field.transform.position = transform.position;
                field.StartField();
            }
            
            base.HandleDeathEvent(_);
        }
    }
}