using DependencyInjection.Runtime;
using Code.Interactable.Items;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Feedbacks
{
    public class ItemDropFeedback : Feedback
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private Vector3 startPosOffset;
        [SerializeField] private PoolItemSO dropItem;
        [SerializeField] private float forcePower;
        [SerializeField] private float dropPercent = 0.7f;
        
        public override void PlayFeedback()
        {
            if (dropPercent < Random.value) return;
            
            var item = _poolManager.Pop<DropItem>(dropItem);
            item.transform.position = transform.position + startPosOffset;

            Vector3 force = Random.insideUnitSphere* forcePower;
            force.y = Mathf.Abs(force.y);
            item.AddForce(force);
        }

        public override void StopFeedback()
        { 
        }
    }
}