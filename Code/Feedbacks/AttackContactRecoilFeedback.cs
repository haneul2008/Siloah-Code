using Code.Players.Modules;
using DG.Tweening;
using UnityEngine;

namespace Feedbacks
{
    /// <summary>
    /// 적중한 프레임에 플레이어 비주얼만 짧게 뒤로 밀어 무기와 대상이 맞닿은 느낌을 만든다.
    /// 게임플레이 루트와 콜라이더는 움직이지 않으므로 Perspective 깊이축 판정에 영향을 주지 않는다.
    /// </summary>
    public class AttackContactRecoilFeedback : Feedback
    {
        [SerializeField] private PlayerAttackComponent attackComponent;
        [Tooltip("비워 두면 PlayerAttackComponent의 EntityRenderer 비주얼을 자동으로 사용합니다.")]
        [SerializeField] private Transform visualTarget;

        private Sequence _recoilSequence;
        private Vector3 _restLocalPosition;
        private bool _hasRestPosition;

        public override void PlayFeedback()
        {
            StopFeedback();

            var actionData = attackComponent?.CurrentActionData;
            if (actionData == null || !actionData.useContactRecoilFeedback ||
                !attackComponent.IsLastAttackSuccess)
                return;

            Transform target = ResolveVisualTarget();
            if (target == null || actionData.contactRecoilDistance <= 0f)
                return;

            _restLocalPosition = target.localPosition;
            _hasRestPosition = true;

            Vector3 worldRecoilDirection = attackComponent.Renderer.IsFacingRight
                ? Vector3.left
                : Vector3.right;
            Vector3 localRecoil = target.parent != null
                ? target.parent.InverseTransformVector(worldRecoilDirection * actionData.contactRecoilDistance)
                : worldRecoilDirection * actionData.contactRecoilDistance;

            target.localPosition = _restLocalPosition + localRecoil;

            _recoilSequence = DOTween.Sequence()
                .AppendInterval(actionData.contactRecoilHoldDuration)
                .Append(target.DOLocalMove(_restLocalPosition, actionData.contactRecoilReturnDuration)
                    .SetEase(actionData.contactRecoilReturnEase))
                .OnComplete(() =>
                {
                    if (target != null)
                        target.localPosition = _restLocalPosition;

                    _hasRestPosition = false;
                    _recoilSequence = null;
                });
        }

        public override void StopFeedback()
        {
            _recoilSequence?.Kill();
            _recoilSequence = null;

            Transform target = ResolveVisualTarget();
            if (_hasRestPosition && target != null)
                target.localPosition = _restLocalPosition;

            _hasRestPosition = false;
        }

        private Transform ResolveVisualTarget()
        {
            if (visualTarget != null)
                return visualTarget;

            return attackComponent?.Renderer?.visual?.transform;
        }
    }
}
