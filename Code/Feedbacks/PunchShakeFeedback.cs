using System;
using DG.Tweening;
using Feedbacks;
using UnityEngine;

namespace Code.Feedbacks
{
    public class PunchShakeFeedback : Feedback
    {
        [SerializeField] private Transform shakeTarget;
        [SerializeField] private float duration = 0.15f;
        [SerializeField] private Vector3 changeSizePercentVec;
        [SerializeField, Tooltip("진동 수")] private int vibrato = 1;
        [SerializeField, Range(0, 1), Tooltip("탄성")] private float elasticity = 0.5f;
        
        private bool _isShaking;
        private Vector3 _originScale;
        
        private void Awake()
        {
            _originScale = shakeTarget.localScale;
        }

        public override void PlayFeedback()
        {
            if (!_isShaking)
            {
                _isShaking = true;
                
                shakeTarget.DOPunchScale(changeSizePercentVec, duration, vibrato, elasticity)
                    .OnComplete(() =>
                    {
                        _isShaking = false;
                        shakeTarget.localScale = _originScale;
                    })
                    .OnKill(() => shakeTarget.localScale = _originScale);
            }
        }

        public override void StopFeedback()
        {
            
        }
    }
}