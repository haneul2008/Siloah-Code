using DG.Tweening;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks
{
    public class PositionShakeFeedback : Feedback
    {
        [SerializeField] private Transform shakeTarget;
        
        [Header("Values")]
        [SerializeField] private float duration;
        [SerializeField] private Ease shakeEase = Ease.Linear;
        [SerializeField] private float shakePower;
        [SerializeField] private int vibrato = 10;
        [SerializeField, Range(0, 180)] private float randomness = 90f;
        [SerializeField] private bool snapping = false;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;
        
        private bool _isShaking;
        private Vector3 _startPosition;

        private void OnTransformParentChanged()
        {
            if (shakeTarget == null)
            {
                shakeTarget = transform.root.GetComponentInChildren<Renderer>()?.transform;
            }
            
            _startPosition = shakeTarget?.localPosition ?? Vector3.zero;
        }

        private void OnEnable()
        {
            if (shakeTarget != null)
                _startPosition = shakeTarget?.localPosition ?? Vector3.zero;
        }

        public override void PlayFeedback()
        {
            if (_isShaking == false)
            {
                _isShaking = true;
                shakeTarget.DOShakePosition(duration, shakePower, vibrato, randomness, snapping,  fadeOut, randomnessMode)
                    .SetEase(shakeEase)
                    .OnComplete(() =>
                    {
                        shakeTarget.localPosition = _startPosition;
                        _isShaking = false;

                    });
            }
        }

        public override void StopFeedback()
        {
        }
    }
}