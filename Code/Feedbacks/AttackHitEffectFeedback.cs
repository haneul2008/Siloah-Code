using Code.Combat;
using Code.Entities;
using Code.Modules;
using Code.Players.Modules;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Feedbacks
{
    public class AttackHitEffectFeedback : Feedback
    {
        [SerializeField] private PlayerAttackComponent attackComponent;
        [SerializeField] private GameEventChannelSO feedbackChannel;

        [Header("Condition")]
        [SerializeField] private bool playOnlyOnNormalHit;
        [SerializeField] private bool playOnlyKilledTargets;

        [Header("Effect")]
        [SerializeField] private bool useAttackActionData;
        [SerializeField] private PoolItemSO hitEffect;
        [SerializeField] private float scale = 1f;

        public override void PlayFeedback()
        {
            if (attackComponent == null || !attackComponent.IsLastAttackSuccess ||
                attackComponent.CurrentActionData?.attackData == null || attackComponent.Owner == null ||
                attackComponent.Renderer == null || ShouldSkipSpecialHit())
                return;

            var actionData = attackComponent.CurrentActionData;
            PoolItemSO effectToPlay = hitEffect;
            float effectScale = scale;
            if (useAttackActionData)
            {
                if (!actionData.useHitEffectFeedback || actionData.hitEffectPoolItem == null)
                    return;

                effectToPlay = actionData.hitEffectPoolItem;
                effectScale *= actionData.hitEffectScale;
            }

            if (effectToPlay == null || effectToPlay.prefab == null || feedbackChannel == null)
                return;

            foreach (IDamageable damageable in attackComponent.CurrentHits)
            {
                if (damageable is not ModuleOwner targetOwner)
                    continue;

                bool isKill = damageable is Entity { IsDead: true };
                if (playOnlyKilledTargets && !isKill)
                    continue;

                Vector3 effectPosition;
                if (!attackComponent.CurrentHitPoints.TryGetValue(damageable, out effectPosition))
                {
                    Vector3 fallbackHitPoint = attackComponent.CurrentActionData.hitPoint;
                    fallbackHitPoint.x *= attackComponent.Renderer.IsFacingRight ? 1f : -1f;
                    effectPosition = attackComponent.Owner.transform.position + fallbackHitPoint;
                    effectPosition.z = targetOwner.transform.position.z;
                }

                Quaternion effectRotation = attackComponent.Renderer.IsFacingRight
                    ? Quaternion.identity
                    : Quaternion.Euler(0f, 180f, 0f);

                feedbackChannel.RaiseEvent(FeedbackEvents.EffectFeedbackEvent.Initializer(
                    effectToPlay, effectPosition, effectRotation,
                    effectToPlay.prefab.transform.localScale * effectScale,
                    unscaledTime: true));
            }
        }

        public override void StopFeedback()
        {
        }

        private bool ShouldSkipSpecialHit()
        {
            return playOnlyOnNormalHit &&
                   (attackComponent.HasCurrentAttackKill ||
                    attackComponent.IsCurrentAttackCritical ||
                    attackComponent.IsCurrentAttackPower ||
                    attackComponent.IsCurrentAttackFinisher);
        }
    }
}
