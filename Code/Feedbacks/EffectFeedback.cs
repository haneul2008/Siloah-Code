using System;
using EventSystem;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Feedbacks
{
    public class EffectFeedback : Feedback<EffectFeedbackContext>
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private PoolItemSO item;
        [SerializeField] private bool isRotationReset;
        [SerializeField] private bool isUseSerializeItem;
        [SerializeField] private float spawnDelayTime;
        [Tooltip("히트스톱 중에도 충돌 이펙트가 전개되어 접촉 프레임을 읽을 수 있게 합니다.")]
        [SerializeField] private bool useUnscaledTime;

        [SerializeField] private bool isFollowMoveParent;
        [SerializeField] private Transform parent;

        public override async void PlayFeedback()
        {
            try
            {
                await Awaitable.WaitForSecondsAsync(spawnDelayTime, destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            
            bool canUseContext = _context != null;
            Vector3 pos = canUseContext ? _context.Position : transform.position;
            Quaternion rot = canUseContext ? _context.Rotation : transform.rotation;
            rot = isRotationReset ? Quaternion.identity : rot;
            
            PoolItemSO effectItem = canUseContext && !isUseSerializeItem ? _context.EffectPooItem : item;
            
            if (!effectItem) return;
            
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                effectItem, pos, rot, effectItem.prefab.transform.localScale
                , isFollowMoveParent, parent, useUnscaledTime);
            feedbackChannel.RaiseEvent(evt);
            _context = null;
        }

        public override void StopFeedback()
        {
            
        }
    }
}
