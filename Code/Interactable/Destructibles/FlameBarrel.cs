using DependencyInjection.Runtime;
using Code.Contexts.Combats;
using Code.Interactable.Obstacles;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Interactable.Destructibles
{
    public class FlameBarrel : Destructible
    {
        [Inject] private PoolManagerMono _poolManager;
        [SerializeField] private PoolItemSO fireFieldItem;
        
        protected override void HandleDeathEvent(IDamageContext _)
        {
            var field = _poolManager.Pop<FireField>(fireFieldItem);
            
            if (field != null)
            {
                field.transform.position = transform.position;
                field.StartField();
            }
            
            base.HandleDeathEvent(_);
        }
    }
}