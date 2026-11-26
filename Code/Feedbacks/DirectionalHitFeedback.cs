using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Enemies.Core;
using Code.Entities;
using Code.Entities.Modules;
using DG.Tweening;
using Feedbacks.Contexts;
using UnityEngine;
using UnityEngine.Serialization;

namespace Feedbacks
{
    /// <summary>
    /// Owns the complete visual hit-reaction timeline for an enemy.
    /// The gameplay/root transform is deliberately untouched so a perspective belt-scroll stage
    /// keeps its depth sorting, navigation and knockback position stable.
    /// </summary>
    public class DirectionalHitFeedback : Feedback<HitFeedbackContext>, IEnemyDataSettable
    {
        private const float CompactDeformationMultiplier = 0.5f;

        [Header("Target")]
        [Tooltip("피격 연출을 적용할 렌더링 Transform입니다. 비워두면 EntityRenderer의 visual을 자동으로 사용합니다.")]
        [SerializeField] private Transform visualTarget;

        [Header("Impact Travel")]
        [Tooltip("일반 공격에 맞았을 때 비주얼이 밀려나는 기본 수평 거리입니다.")]
        [SerializeField, Min(0f)] private float normalDistance = 0.15f;
        [Tooltip("강공격에 맞았을 때 비주얼이 밀려나는 기본 수평 거리입니다.")]
        [SerializeField, Min(0f)] private float heavyDistance = 0.25f;
        [Tooltip("치명타일 때 수평 이동 거리에 곱하는 배율입니다.")]
        [SerializeField, Min(1f)] private float criticalMultiplier = 1.25f;
        [Tooltip("적이 공중에 있을 때 수평 이동 거리에 곱하는 배율입니다.")]
        [SerializeField, Min(0f)] private float airborneMultiplier = 0.78f;
        [Tooltip("이 공격으로 적이 사망했을 때 수평 이동 거리에 곱하는 배율입니다.")]
        [SerializeField, Min(1f)] private float killMultiplier = 1.45f;
        [Tooltip("피격 순간 비주얼이 위로 들리는 기본 거리입니다.")]
        [SerializeField, Min(0f)] private float verticalDistance = 0.04f;
        [Tooltip("강공격일 때 위쪽 이동 거리에 곱하는 배율입니다.")]
        [SerializeField, Min(1f)] private float heavyLiftMultiplier = 1.45f;
        [Tooltip("치명타일 때 위쪽 이동 거리에 곱하는 배율입니다.")]
        [SerializeField, Min(1f)] private float criticalLiftMultiplier = 1.2f;
        [Tooltip("비주얼이 원래 위치에서 수평으로 이동할 수 있는 최대 거리입니다.")]
        [SerializeField, Min(0f)] private float maxVisualDistance = 0.3f;
        [FormerlySerializedAs("counterDistanceRatio")]
        [InspectorName("1차 안착 거리 비율")]
        [Tooltip("첫 번째 반동 자세에 최초 이동 거리가 얼마나 남아 있을지를 나타내는 비율입니다.")]
        [SerializeField, Range(0f, 1f)] private float firstSettleDistanceRatio = 0.52f;
        [FormerlySerializedAs("echoDistanceRatio")]
        [InspectorName("2차 안착 거리 비율")]
        [Tooltip("두 번째 잔진동 자세에 최초 이동 거리가 얼마나 남아 있을지를 나타내는 비율입니다.")]
        [SerializeField, Range(0f, 1f)] private float secondSettleDistanceRatio = 0.18f;

        [Header("Silhouette")]
        [Tooltip("피격 순간 비주얼이 가로로 찌그러지는 기본 강도입니다.")]
        [SerializeField, Range(0f, 0.5f)] private float horizontalSquash = 0.15f;
        [Tooltip("피격 순간 비주얼이 세로로 늘어나는 기본 강도입니다.")]
        [SerializeField, Range(0f, 0.5f)] private float verticalStretch = 0.1f;
        [Tooltip("강공격일 때 실루엣 변형 강도에 곱하는 배율입니다.")]
        [SerializeField, Min(1f)] private float heavySilhouetteMultiplier = 1.5f;
        [Tooltip("치명타일 때 실루엣 변형 강도에 곱하는 배율입니다.")]
        [SerializeField, Min(1f)] private float criticalSilhouetteMultiplier = 1.35f;
        [Tooltip("첫 번째 반동 자세에서 반대 방향으로 변형되는 강도의 비율입니다.")]
        [SerializeField, Range(0f, 1f)] private float counterStretchRatio = 0.55f;
        [Tooltip("두 번째 잔진동 자세에서 최초 찌그러짐이 남아 있는 비율입니다.")]
        [SerializeField, Range(0f, 1f)] private float echoSquashRatio = 0.2f;
        [Tooltip("가로·세로 스케일 변형에 적용되는 최대 제한값입니다.")]
        [SerializeField, Range(0.05f, 0.45f)] private float maxDeformation = 0.24f;

        [Header("Rotation Shake")]
        [InspectorName("전체 회전 강도")]
        [Tooltip("타격 포즈 전체의 회전량에 곱하는 배율입니다.")]
        [SerializeField, Min(0f)] private float rotationMultiplier = 1.5f;
        [InspectorName("1차 반대 흔들림 비율")]
        [Tooltip("최초 회전의 반대 방향으로 꺾이는 첫 번째 흔들림의 비율입니다.")]
        [SerializeField, Range(0f, 1f)] private float counterRotationRatio = 0.45f;
        [InspectorName("2차 되돌림 흔들림 비율")]
        [Tooltip("최초 회전 방향으로 다시 꺾이는 두 번째 흔들림의 비율입니다.")]
        [SerializeField, Range(0f, 1f)] private float echoRotationRatio = 0.22f;
        [InspectorName("재피격 회전 흔들림 각도")]
        [Tooltip("기존 회전이 끝나기 전에 다시 맞았을 때 현재 회전각을 중심으로 좌우에 추가되는 최대 흔들림 각도입니다.")]
        [SerializeField, Range(0f, 5f)] private float repeatedHitRotationDegrees = 1.5f;

        [Header("Pose Timing")]
        [Tooltip("활성화하면 Time.timeScale을 무시하고 피격 연출을 재생합니다. 히트 스톱 중 자세를 유지하려면 비활성화합니다.")]
        [SerializeField] private bool useUnscaledTime;
        [InspectorName("리미티드 애니메이션 사용")]
        [Tooltip("활성화하면 피격 포즈 사이의 중간 동작을 생략하고 각 포즈를 지정 FPS만큼 유지합니다.")]
        [SerializeField] private bool useSteppedRecovery = true;
        [InspectorName("리미티드 애니메이션 FPS")]
        [Tooltip("계단식 복귀에서 초당 보여줄 피격 포즈 수입니다. 12는 24fps 애니메이션의 2콤마와 같은 노출 간격입니다.")]
        [SerializeField, Range(6, 30)] private int limitedAnimationFps = 12;
        [InspectorName("재피격 스케일 FPS")]
        [Tooltip("2타부터 스케일 포즈가 바뀌는 속도입니다. 회전은 기존 리미티드 애니메이션 FPS를 유지합니다.")]
        [SerializeField, Range(12, 30)] private int repeatedHitScaleFps = 18;
        [Tooltip("일반 공격 피격 연출의 전체 지속 시간입니다.")]
        [SerializeField, Min(0.01f)] private float normalDuration = 0.085f;
        [Tooltip("강공격 피격 연출의 전체 지속 시간입니다.")]
        [SerializeField, Min(0.01f)] private float heavyDuration = 0.105f;
        [Tooltip("치명타일 때 전체 연출 시간에 곱하는 배율입니다.")]
        [SerializeField, Range(0.5f, 1.5f)] private float criticalDurationMultiplier = 1f;
        [Tooltip("실루엣의 찌그러짐과 늘어남을 연출하는 시간입니다.")]
        [SerializeField, Min(0.02f)] private float squashStretchDuration = 0.055f;
        [Tooltip("전체 연출 시간 중 최초 타격 자세를 유지하는 시간의 비율입니다.")]
        [SerializeField, Range(0.05f, 0.6f)] private float impactHoldRatio = 0.28f;
        [Tooltip("전체 연출 시간 중 첫 번째 반동 자세를 유지하는 시간의 비율입니다.")]
        [SerializeField, Range(0.05f, 0.4f)] private float counterHoldRatio = 0.14f;
        [Tooltip("전체 연출 시간 중 두 번째 잔진동 자세를 유지하는 시간의 비율입니다.")]
        [SerializeField, Range(0.05f, 0.3f)] private float echoHoldRatio = 0.1f;
        [FormerlySerializedAs("scaleSnapBackTimeRatio")]
        [Tooltip("실루엣 변형 시간 중 원래 스케일로 복귀하는 데 사용하는 시간의 비율입니다.")]
        [SerializeField, Range(0.05f, 0.5f)] private float scaleRecoveryRatio = 0.18f;

        [Header("Easing")]
        [Tooltip("리미티드 애니메이션을 끈 경우, 마지막 잔진동 자세에서 위치와 회전이 원래 상태로 돌아올 때 사용하는 Ease입니다.")]
        [SerializeField] private Ease recoveryEase = Ease.OutQuad;
        [Tooltip("리미티드 애니메이션을 끈 경우, 변형된 실루엣의 스케일이 원래 크기로 돌아올 때 사용하는 Ease입니다.")]
        [SerializeField] private Ease scaleRecoveryEase = Ease.OutExpo;

        [Header("Damage / Combo Accent")]
        [Tooltip("대미지에 따른 연출 강도 보너스가 최대치에 도달하는 기준 대미지입니다.")]
        [SerializeField, Min(1)] private int damageForMaxBonus = 30;
        [Tooltip("대미지에 따라 추가할 수 있는 최대 연출 강도입니다.")]
        [SerializeField, Range(0f, 1f)] private float maxDamageBonus = 0.3f;
        [Tooltip("이 시간 안에 다시 피격되면 연속 피격으로 판정합니다.")]
        [SerializeField, Min(0f)] private float comboWindow = 0.4f;
        [Tooltip("연속 피격 횟수마다 추가되는 연출 강도입니다.")]
        [SerializeField, Range(0f, 0.25f)] private float comboBonusPerHit = 0.05f;
        [Tooltip("연속 피격으로 추가할 수 있는 최대 연출 강도입니다.")]
        [SerializeField, Range(0f, 0.5f)] private float maxComboBonus = 0.2f;

        private Entity _owner;
        private Vector3 _originLocalPosition;
        private Vector3 _originLocalScale;
        private Quaternion _originLocalRotation;
        private Sequence _reactionSequence;
        private bool _initialized;
        private float _lastHitTime = float.NegativeInfinity;
        private int _comboHitCount;
        private bool _continueFromInterruptedReaction;
        private Vector3 _interruptedLocalPosition;
        private float _interruptedRotationOffset;
        private EnemyHitReactionPreset _reactionPreset =
            EnemyHitReactionPreset.Get(EnemyHitReactionGrade.Standard);

        private void Awake() => TryInitializeTarget();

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

            if (hitContext?.DamageContext?.Attacker?.AttackerTrm == null || !TryInitializeTarget())
                return;

            bool hasActiveReaction = _reactionSequence != null && _reactionSequence.IsActive();
            bool isRepeatedDuringReaction = _continueFromInterruptedReaction || hasActiveReaction;
            Vector3 repeatedPosition = _continueFromInterruptedReaction
                ? _interruptedLocalPosition
                : visualTarget.localPosition;
            float repeatedRotationOffset = _continueFromInterruptedReaction
                ? _interruptedRotationOffset
                : GetCurrentRotationOffset();
            _continueFromInterruptedReaction = false;
            StopReaction(!isRepeatedDuringReaction);

            IDamageContext damageContext = hitContext.DamageContext;
            bool isHeavy = damageContext.AttackData?.attackType == AttackType.Power;
            bool isCritical = damageContext.IsCritical;
            bool useCompactReaction = damageContext is DamageContext { UseCompactHitReaction: true }
                                      && damageContext.AttackData?.attackType == AttackType.Normal
                                      && !isCritical && !_owner.IsDead;
            float awayDirection = Mathf.Sign(
                _owner.transform.position.x - damageContext.Attacker.AttackerTrm.position.x);
            if (Mathf.Approximately(awayDirection, 0f))
                awayDirection = 1f;

            float accent = CalculateAccent(hitContext.Damage);
            bool isFollowUpHit = _comboHitCount > 0;
            float travel = (isHeavy ? heavyDistance : normalDistance) * accent;
            if (isCritical)
                travel *= criticalMultiplier;
            travel *= _reactionPreset.PositionMultiplier;
            if (_owner.CheckIsAirborne())
                travel *= airborneMultiplier;
            if (_owner.IsDead)
                travel *= killMultiplier;
            travel = Mathf.Min(travel, maxVisualDistance);

            float silhouette = accent * _reactionPreset.SquashMultiplier;
            if (isHeavy)
                silhouette *= heavySilhouetteMultiplier;
            if (isCritical)
                silhouette *= criticalSilhouetteMultiplier;
            float duration = (isHeavy ? heavyDuration : normalDuration) * _reactionPreset.DurationMultiplier;
            if (isCritical)
                duration *= criticalDurationMultiplier;

            float impactHold = duration * impactHoldRatio;
            float counterHold = duration * counterHoldRatio;
            float echoHold = duration * echoHoldRatio;
            float recoveryDuration = Mathf.Max(duration - impactHold - counterHold - echoHold, 0.02f);
            float deformationDuration = Mathf.Min(squashStretchDuration, duration);
            float scaleRecoveryDuration = deformationDuration * scaleRecoveryRatio;
            float scaleRecoveryStart = deformationDuration - scaleRecoveryDuration;

            float lift = verticalDistance * _reactionPreset.PositionMultiplier;
            if (isHeavy)
                lift *= heavyLiftMultiplier;
            if (isCritical)
                lift *= criticalLiftMultiplier;
            Vector3 verticalOffset = Vector3.up * lift;
            Vector3 impactPosition = _originLocalPosition
                                     + Vector3.right * awayDirection * travel
                                     + verticalOffset;
            Vector3 counterPosition = _originLocalPosition
                                      + Vector3.right * awayDirection * travel * firstSettleDistanceRatio
                                      + verticalOffset * 0.42f;
            Vector3 echoPosition = _originLocalPosition
                                   + Vector3.right * awayDirection * travel * secondSettleDistanceRatio
                                   + verticalOffset * 0.14f;

            Vector3 impactScale = CreateImpactScale(silhouette);
            Vector3 counterScale = CreateCounterScale(silhouette * counterStretchRatio);
            if (useCompactReaction)
            {
                // Reduce the final deformation, including capped hits, without changing timing.
                impactScale = Vector3.Lerp(_originLocalScale, impactScale, CompactDeformationMultiplier);
                counterScale = Vector3.Lerp(_originLocalScale, counterScale, CompactDeformationMultiplier);
            }
            Vector3 echoScale = Vector3.Lerp(_originLocalScale, impactScale, echoSquashRatio);

            float rotation = awayDirection * _reactionPreset.RotationDegrees * rotationMultiplier;
            Quaternion impactRotation = _originLocalRotation * Quaternion.Euler(0f, 0f, -rotation);
            Quaternion counterRotation = _originLocalRotation * Quaternion.Euler(
                0f, 0f, rotation * counterRotationRatio * _reactionPreset.CounterSwingMultiplier);
            Quaternion echoRotation = _originLocalRotation * Quaternion.Euler(
                0f, 0f, -rotation * echoRotationRatio * _reactionPreset.SettleSwingMultiplier);

            if (isRepeatedDuringReaction)
            {
                // Do not restart the large travel/rotation arc. Keep the current displaced pose
                // and add only a subtle rotation shake around its current angle.
                impactPosition = repeatedPosition;
                counterPosition = repeatedPosition;
                echoPosition = repeatedPosition;

                float repeatedShake = repeatedHitRotationDegrees;
                float rotationLimit = Mathf.Abs(rotation);
                float impactOffset = Mathf.Clamp(
                    repeatedRotationOffset - awayDirection * repeatedShake,
                    -rotationLimit,
                    rotationLimit);
                float counterOffset = Mathf.Clamp(
                    repeatedRotationOffset + awayDirection * repeatedShake * 0.5f,
                    -rotationLimit,
                    rotationLimit);
                impactRotation = _originLocalRotation * Quaternion.Euler(0f, 0f, impactOffset);
                counterRotation = _originLocalRotation * Quaternion.Euler(0f, 0f, counterOffset);
                echoRotation = _originLocalRotation * Quaternion.Euler(0f, 0f, repeatedRotationOffset);
            }

            // Deliberate pose snaps make the hit readable as hand-authored impact frames.
            ApplyPose(impactPosition, impactScale, impactRotation);
            _reactionSequence = DOTween.Sequence().SetUpdate(useUnscaledTime);

            if (useCompactReaction)
            {
                // Opted-in normals have a fixed time budget, independent of the 12 fps
                // special-hit poses. Fit counter-stretch and echo inside the short
                // deformation budget while position/rotation settle independently.
                float compactImpactHold = Mathf.Min(impactHold, deformationDuration);
                Quaternion settleRotation = Quaternion.Slerp(
                    _originLocalRotation, impactRotation, secondSettleDistanceRatio);
                _reactionSequence
                    .AppendInterval(compactImpactHold)
                    .AppendCallback(() => ApplyMotionPose(counterPosition, settleRotation))
                    .AppendInterval(duration - compactImpactHold)
                    .AppendCallback(RestoreVisual)
                    .InsertCallback(deformationDuration * 0.38f, () => visualTarget.localScale = counterScale)
                    .InsertCallback(deformationDuration * 0.62f, () => visualTarget.localScale = echoScale)
                    .InsertCallback(deformationDuration, () => visualTarget.localScale = _originLocalScale);
            }
            else if (useSteppedRecovery)
            {
                float impactPoseHold = QuantizePoseHold(impactHold);
                float counterPoseHold = QuantizePoseHold(counterHold);
                float echoPoseHold = QuantizePoseHold(echoHold + recoveryDuration);

                if (isFollowUpHit)
                {
                    // Rotation keeps its original limited-animation timing. Scale uses a separate,
                    // faster stepped track so it can show counter-stretch and echo before returning.
                    float scalePoseInterval = 1f / Mathf.Max(1, repeatedHitScaleFps);
                    _reactionSequence
                        .AppendInterval(impactPoseHold)
                        .AppendCallback(() => ApplyMotionPose(counterPosition, counterRotation))
                        .AppendInterval(counterPoseHold)
                        .AppendCallback(() => ApplyMotionPose(echoPosition, echoRotation))
                        .AppendInterval(echoPoseHold)
                        .AppendCallback(RestoreVisual)
                        .InsertCallback(scalePoseInterval, () => visualTarget.localScale = counterScale)
                        .InsertCallback(scalePoseInterval * 2f, () => visualTarget.localScale = echoScale)
                        .InsertCallback(scalePoseInterval * 3f, () => visualTarget.localScale = _originLocalScale);
                }
                else
                {
                    // Each drawing is held for a whole limited-animation frame. Position, rotation
                    // and silhouette all change together, so no in-between pose is rendered.
                    _reactionSequence
                        .AppendInterval(impactPoseHold)
                        .AppendCallback(() => ApplyPose(counterPosition, counterScale, counterRotation))
                        .AppendInterval(counterPoseHold)
                        .AppendCallback(() => ApplyPose(echoPosition, echoScale, echoRotation))
                        .AppendInterval(echoPoseHold)
                        .AppendCallback(RestoreVisual);
                }
            }
            else
            {
                _reactionSequence
                    .AppendInterval(impactHold)
                    .AppendCallback(() => ApplyMotionPose(counterPosition, counterRotation))
                    .AppendInterval(counterHold)
                    .AppendCallback(() => ApplyMotionPose(echoPosition, echoRotation))
                    .AppendInterval(echoHold)
                    .Append(visualTarget.DOLocalMove(_originLocalPosition, recoveryDuration).SetEase(recoveryEase))
                    .Join(visualTarget.DOLocalRotateQuaternion(_originLocalRotation, recoveryDuration).SetEase(recoveryEase))
                    .InsertCallback(deformationDuration * 0.38f, () => visualTarget.localScale = counterScale)
                    .InsertCallback(deformationDuration * 0.62f, () => visualTarget.localScale = echoScale)
                    .Insert(scaleRecoveryStart,
                        visualTarget.DOScale(_originLocalScale, scaleRecoveryDuration).SetEase(scaleRecoveryEase));
            }

            _reactionSequence
                .OnComplete(RestoreVisual);
        }

        private float QuantizePoseHold(float duration)
        {
            float poseInterval = 1f / Mathf.Max(1, limitedAnimationFps);
            return Mathf.Max(poseInterval, Mathf.Ceil(duration / poseInterval) * poseInterval);
        }

        private float CalculateAccent(int damage)
        {
            float currentTime = Time.unscaledTime;
            if (currentTime - _lastHitTime <= comboWindow)
                _comboHitCount++;
            else
                _comboHitCount = 0;
            _lastHitTime = currentTime;

            float damageBonus = Mathf.InverseLerp(0f, Mathf.Max(1, damageForMaxBonus), damage)
                                * maxDamageBonus;
            float comboBonus = Mathf.Min(_comboHitCount * comboBonusPerHit, maxComboBonus);
            return 1f + damageBonus + comboBonus;
        }

        private Vector3 CreateImpactScale(float strength)
        {
            float squash = Mathf.Min(horizontalSquash * strength, maxDeformation);
            float stretch = Mathf.Min(verticalStretch * strength, maxDeformation);
            return new Vector3(
                _originLocalScale.x * (1f - squash),
                _originLocalScale.y * (1f + stretch),
                _originLocalScale.z);
        }

        private Vector3 CreateCounterScale(float strength)
        {
            float stretch = Mathf.Min(verticalStretch * strength, maxDeformation);
            float squash = Mathf.Min(horizontalSquash * strength * 0.5f, maxDeformation);
            return new Vector3(
                _originLocalScale.x * (1f + stretch),
                _originLocalScale.y * (1f - squash),
                _originLocalScale.z);
        }

        private void ApplyPose(Vector3 position, Vector3 scale, Quaternion rotation)
        {
            visualTarget.localPosition = position;
            visualTarget.localScale = scale;
            visualTarget.localRotation = rotation;
        }

        private void ApplyMotionPose(Vector3 position, Quaternion rotation)
        {
            visualTarget.localPosition = position;
            visualTarget.localRotation = rotation;
        }

        private bool TryInitializeTarget()
        {
            if (_initialized)
                return visualTarget != null;

            _owner = GetComponentInParent<Entity>();
            if (visualTarget == null)
                visualTarget = _owner?.GetModule<EntityRenderer>()?.Visual?.transform;
            if (visualTarget == null)
                return false;

            _originLocalPosition = visualTarget.localPosition;
            _originLocalScale = visualTarget.localScale;
            _originLocalRotation = visualTarget.localRotation;
            _initialized = true;
            return true;
        }

        private void StopReaction(bool restoreVisual = true)
        {
            if (_reactionSequence != null && _reactionSequence.IsActive())
                _reactionSequence.Kill();
            _reactionSequence = null;
            if (restoreVisual)
                RestoreVisual();
        }

        private void RestoreVisual()
        {
            if (!_initialized || visualTarget == null)
                return;
            ApplyPose(_originLocalPosition, _originLocalScale, _originLocalRotation);
        }

        private float GetCurrentRotationOffset()
        {
            Quaternion relativeRotation = Quaternion.Inverse(_originLocalRotation)
                                          * visualTarget.localRotation;
            return Mathf.DeltaAngle(0f, relativeRotation.eulerAngles.z);
        }

        public override void StopFeedback()
        {
            // FeedbackPlayer stops every feedback immediately before replaying it. When a new
            // context is already queued, preserve the active pose so PlayFeedback can treat the
            // next call as a weak re-hit instead of restarting the full first-hit rotation.
            bool hasQueuedHit = _context != null;
            bool hasActiveReaction = _reactionSequence != null && _reactionSequence.IsActive();
            if (hasQueuedHit && hasActiveReaction && TryInitializeTarget())
            {
                _interruptedLocalPosition = visualTarget.localPosition;
                _interruptedRotationOffset = GetCurrentRotationOffset();
                _continueFromInterruptedReaction = true;
                StopReaction(false);
                return;
            }

            _continueFromInterruptedReaction = false;
            StopReaction();
        }

        private void OnDestroy()
        {
            if (_reactionSequence != null && _reactionSequence.IsActive())
                _reactionSequence.Kill();
        }
    }
}
