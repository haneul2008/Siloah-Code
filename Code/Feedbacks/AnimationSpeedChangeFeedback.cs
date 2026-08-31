using System.Collections;
using Code.Players.Modules;
using UnityEngine;

namespace Feedbacks
{
    public class AnimationSpeedChangeFeedback : Feedback
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private float duration;
        [SerializeField] private float changeSpeed;
        [Tooltip("현재 공격 데이터가 포즈 정지를 덮어쓰도록 설정된 경우 공격별 시간을 사용합니다.")]
        [SerializeField] private bool useAttackActionData;
        [SerializeField] private PlayerAttackComponent attackComponent;
        
        private Coroutine _changeCoroutine;
        
        public override void PlayFeedback()
        {
            if (_animator == null) return;

            if (_changeCoroutine != null)
            {
                StopCoroutine(_changeCoroutine);
            }

            float appliedDuration = duration;
            if (useAttackActionData &&
                attackComponent?.CurrentActionData is { overrideContactPoseFreeze: true } actionData)
            {
                appliedDuration = actionData.contactPoseFreezeDuration;
            }

            _changeCoroutine = StartCoroutine(ChangeSpeedCoroutine(appliedDuration));
        }

        private IEnumerator ChangeSpeedCoroutine(float appliedDuration)
        {
            _animator.speed = changeSpeed;
            yield return new WaitForSecondsRealtime(appliedDuration);
            _animator.speed = 1;
            _changeCoroutine = null;
        }

        public override void StopFeedback()
        {
            if (_changeCoroutine != null)
            {
                StopCoroutine(_changeCoroutine);
                _changeCoroutine = null;
            }

            if (_animator != null)
                _animator.speed = 1;
        }
    }
}
