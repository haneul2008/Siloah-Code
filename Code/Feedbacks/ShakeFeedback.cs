using DG.Tweening;
using UnityEngine;

namespace Feedbacks
{
    public class ShakeFeedback : Feedback
    {
        [SerializeField] private Transform shakeTarget;
        
        [Header("Values")]
        [SerializeField] private float duration;
        [SerializeField] private Ease shakeEase = Ease.Linear;
        [SerializeField] private float shakePower;
        [SerializeField] private int vibrato = 10;
        [SerializeField, Range(0, 180)] private float randomness = 90f;
        [SerializeField] private bool fadeOut = true;
        [SerializeField] private ShakeRandomnessMode randomnessMode = ShakeRandomnessMode.Full;
        
        private bool _isShaking;
        private Vector3 _startScale;

        private void OnTransformParentChanged()
        {
            if (shakeTarget == null)
            {
                shakeTarget = transform.root.GetComponentInChildren<Renderer>()?.transform;
            }
            
            _startScale = shakeTarget?.localScale ?? Vector3.zero;
        }

        private void OnEnable()
        {
            if (shakeTarget != null)
                _startScale = shakeTarget?.localScale ?? Vector3.zero;
        }

        public override void PlayFeedback()
        {
            if (_isShaking == false)
            {
                _isShaking = true;
                shakeTarget?.DOShakeScale(duration, shakePower, vibrato, randomness, fadeOut, randomnessMode)
                    .SetEase(shakeEase)
                    .OnComplete(() =>
                    {
                        _isShaking = false;
                        shakeTarget.localScale = _startScale;
                    });
            }
        }

        public override void StopFeedback()
        {
        }
    }
}