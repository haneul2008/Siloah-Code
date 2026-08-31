using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Enemies.Core;
using Code.Entities;
using Code.Entities.Modules;
using DG.Tweening;
using Feedbacks.Contexts;
using UnityEngine;

namespace Feedbacks
{
    public class EnemyHitSquashFeedback : Feedback<HitFeedbackContext>, IEnemyDataSettable
    {
        [Header("Target")]
        [SerializeField] private Transform squashTarget;

        [Header("Squash")]
        [SerializeField] private float normalSquash = 0.08f;
        [SerializeField] private float normalStretch = 0.06f;
        [SerializeField] private float heavyMultiplier = 1.45f;
        [SerializeField] private float criticalMultiplier = 1.65f;
        [SerializeField, Range(0.5f, 1f)] private float criticalDurationMultiplier = 0.78f;
        [SerializeField, Range(1f, 1.5f)] private float criticalImmediateImpactMultiplier = 1.2f;
        [SerializeField] private float killMultiplier = 2f;

        [Header("Damage Weight")]
        [SerializeField] private int damageForMaxBonus = 30;
        [SerializeField] private float maxDamageBonus = 0.35f;

        [Header("Combo Weight")]
        [SerializeField] private float comboWindow = 0.35f;
        [SerializeField] private float comboBonusPerHit = 0.08f;
        [SerializeField] private float maxComboBonus = 0.3f;

        [Header("Tween")]
        [SerializeField] private float duration = 0.12f;
        [SerializeField, Range(0.1f, 0.8f)] private float impactRatio = 0.3f;
        [SerializeField, Range(0f, 1f)] private float immediateImpactRatio = 0.6f;
        [SerializeField, Range(0.05f, 0.5f)] private float reboundTimeRatio = 0.25f;
        [SerializeField, Range(0f, 0.5f)] private float reboundScaleRatio = 0.18f;

        private Entity _owner;
        private Vector3 _originScale;
        private Quaternion _originLocalRotation;
        private Tween _squashTween;
        private bool _isInitialized;
        private float _lastHitTime = float.NegativeInfinity;
        private int _consecutiveHitCount;
        private int _silhouettePoseIndex;
        private EnemyHitReactionPreset _reactionPreset =
            EnemyHitReactionPreset.Get(EnemyHitReactionGrade.Standard);

        private void Awake()
        {
            TryInitializeTarget();
        }

        public void SetEnemyData(EnemyDataSO enemyData)
        {
            _reactionPreset = EnemyHitReactionPreset.Get(enemyData.hitReactionGrade);
        }

        public void SetupFeedback(IDamageContext damageContext, int damage)
        {
            Setup(new HitFeedbackContext(damageContext, damage));
        }

        public override void PlayFeedback()
        {
            HitFeedbackContext hitContext = _context;
            _context = null;

            if (hitContext?.DamageContext == null || !TryInitializeTarget())
                return;

            _squashTween?.Kill();
            squashTarget.localScale = _originScale;
            squashTarget.localRotation = _originLocalRotation;

            float multiplier = GetHitMultiplier(hitContext) * _reactionPreset.SquashMultiplier;
            bool useFirstPose = _silhouettePoseIndex++ % 2 == 0;
            Vector3 impactScale = useFirstPose
                ? new Vector3(
                    Mathf.Max(0.05f, _originScale.x - normalSquash * multiplier),
                    _originScale.y + normalStretch * multiplier,
                    _originScale.z)
                : new Vector3(
                    _originScale.x + normalStretch * multiplier * 0.35f,
                    Mathf.Max(0.05f, _originScale.y - normalSquash * multiplier * 0.35f),
                    _originScale.z);
            Vector3 reboundScale = new(
                _originScale.x + normalStretch * multiplier * reboundScaleRatio,
                Mathf.Max(0.05f, _originScale.y - normalSquash * multiplier * reboundScaleRatio),
                _originScale.z);

            Transform attackerTransform = hitContext.DamageContext.Attacker?.AttackerTrm;
            float awayDirection = attackerTransform == null
                ? 1f
                : Mathf.Sign(_owner.transform.position.x - attackerTransform.position.x);
            if (Mathf.Approximately(awayDirection, 0f))
                awayDirection = 1f;

            float poseRotationMultiplier = useFirstPose ? -1f : 0.45f;
            Quaternion impactRotation = _originLocalRotation * Quaternion.Euler(
                0f, 0f, awayDirection * _reactionPreset.RotationDegrees * poseRotationMultiplier);
            Quaternion reboundRotation = _originLocalRotation * Quaternion.Euler(
                0f, 0f, awayDirection * _reactionPreset.RotationDegrees * 0.2f);
            bool isCritical = hitContext.DamageContext.IsCritical;
            float reactionDuration = isCritical ? duration * criticalDurationMultiplier : duration;
            reactionDuration *= _reactionPreset.DurationMultiplier;
            float appliedImmediateImpactRatio = isCritical
                ? Mathf.Clamp01(immediateImpactRatio * criticalImmediateImpactMultiplier)
                : immediateImpactRatio;
            float impactDuration = reactionDuration * impactRatio;
            float reboundDuration = reactionDuration * reboundTimeRatio;
            float recoveryDuration = Mathf.Max(reactionDuration - impactDuration - reboundDuration, 0.01f);

            squashTarget.localScale = Vector3.Lerp(_originScale, impactScale, appliedImmediateImpactRatio);
            squashTarget.localRotation = impactRotation;

            _squashTween = DOTween.Sequence()
                .AppendInterval(impactDuration)
                .AppendCallback(() =>
                {
                    squashTarget.localScale = reboundScale;
                    squashTarget.localRotation = reboundRotation;
                })
                .AppendInterval(reboundDuration)
                .AppendCallback(RestoreSilhouette)
                .AppendInterval(recoveryDuration)
                .OnComplete(RestoreScale)
                .OnKill(RestoreScale);
        }

        private float GetHitMultiplier(HitFeedbackContext hitContext)
        {
            IDamageContext damageContext = hitContext.DamageContext;
            float multiplier = 1f;

            if (damageContext.AttackData?.attackType == AttackType.Power)
                multiplier *= heavyMultiplier;
            if (damageContext.IsCritical)
                multiplier *= criticalMultiplier;
            if (_owner != null && _owner.IsDead)
                multiplier *= killMultiplier;

            float safeDamageForMaxBonus = Mathf.Max(damageForMaxBonus, 1);
            float damageBonus = Mathf.InverseLerp(0f, safeDamageForMaxBonus, hitContext.Damage) * maxDamageBonus;
            float currentTime = Time.unscaledTime;
            if (currentTime - _lastHitTime <= comboWindow)
                _consecutiveHitCount++;
            else
                _consecutiveHitCount = 0;
            _lastHitTime = currentTime;

            float comboBonus = Mathf.Min(_consecutiveHitCount * comboBonusPerHit, maxComboBonus);
            return multiplier * (1f + damageBonus + comboBonus);
        }

        private bool TryInitializeTarget()
        {
            if (_isInitialized)
                return squashTarget != null;

            _owner = GetComponentInParent<Entity>();
            if (squashTarget == null)
            {
                EntityRenderer entityRenderer = _owner?.GetModule<EntityRenderer>();
                squashTarget = entityRenderer?.visual?.transform;
            }

            if (squashTarget == null)
                return false;

            _originScale = squashTarget.localScale;
            _originLocalRotation = squashTarget.localRotation;
            _isInitialized = true;
            return true;
        }

        private void RestoreScale()
        {
            if (_isInitialized && squashTarget != null)
                RestoreSilhouette();
        }

        private void RestoreSilhouette()
        {
            squashTarget.localScale = _originScale;
            squashTarget.localRotation = _originLocalRotation;
        }

        public override void StopFeedback()
        {
            _squashTween?.Kill();
            RestoreScale();
        }
    }
}
