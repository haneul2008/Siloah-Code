using Code.Combat.Attacks;
using Code.Detectors.Datas;
using DG.Tweening;
using Feedbacks.Contexts;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Players.AttackSystem.Data
{
    [CreateAssetMenu(fileName = "AttackActionData", menuName = "SO/Combat/AttackActionData", order = 0)]
    public class AttackActionDataSO : ScriptableObject
    {
        public AttackDataSO attackData;
        public DetectorDataSO casterData;
        public bool canContinueAttack = true;
        
        [Tooltip("이 평타에서 차징 준비로 연결할 수 있습니다. 평타 콤보 종료 여부와 독립적입니다.")]
        public bool canChainToCharge = true;

        [Header("Hit Feedback")]
        [Tooltip("일반 적중 시 짧은 피격 복귀와 공격자 반동을 사용합니다. 킬·치명타·강공격에는 적용하지 않습니다.")]
        public bool useCompactHitReaction;
        public bool useImpulseFeedback = true;
        public ImpulseFeedbackDataSO impulseData;
        public bool useHitEffectFeedback = true;
        public PoolItemSO hitEffectPoolItem;

        [Tooltip("공통 HitEffectFeedback의 크기에 곱해지는 공격별 배율입니다.")]
        [Min(0f)] public float hitEffectScale = 1f;

        [Header("Hit Stop")]
        [Tooltip("이 공격이 적중했을 때 공격별 히트스톱 값을 사용합니다.")]
        public bool useHitStopFeedback = true;
        [Range(0f, 1f)] public float hitStopTimeScale = 0.12f;
        [Min(0f)] public float hitStopDuration = 0.04f;

        [Header("Attacker Contact Recoil")]
        [Tooltip("적중 순간 플레이어의 비주얼만 공격 반대 방향으로 밀어 접촉감을 만듭니다. 루트와 판정 위치는 움직이지 않습니다.")]
        public bool useContactRecoilFeedback;
        [Min(0f)] public float contactRecoilDistance = 0.03f;
        [Min(0f)] public float contactRecoilHoldDuration = 0.012f;
        [Min(0f)] public float contactRecoilReturnDuration = 0.035f;
        public Ease contactRecoilReturnEase = Ease.OutCubic;

        [Header("Contact Pose Freeze")]
        [Tooltip("공통 공격 포즈 정지 시간을 이 공격의 값으로 덮어씁니다.")]
        public bool overrideContactPoseFreeze;
        [Min(0f)] public float contactPoseFreezeDuration = 0.018f;

        [Header("Perspective Camera Punch")]
        [Tooltip("Perspective 카메라의 위치 대신 FOV를 짧게 변화시켜 깊이축 멀미와 조준 오차를 줄입니다.")]
        public bool useCameraZoomFeedback;
        [Tooltip("음수는 순간적으로 당겨지는 느낌을 냅니다. Perspective에서는 작은 값부터 조정하세요.")]
        [Range(-2f, 2f)] public float cameraZoomFovDelta = -0.1f;
        [Min(0f)] public float cameraZoomDuration = 0.1f;
        public Ease cameraZoomEase = Ease.OutQuad;

        public Vector3 hitPoint;
    }
}
