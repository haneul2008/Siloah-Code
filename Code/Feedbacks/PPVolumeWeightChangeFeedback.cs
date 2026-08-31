using System;
using DG.Tweening;
using Feedbacks;
using UnityEngine;
using UnityEngine.Rendering;

namespace Code.Feedbacks
{
    public class PPVolumeWeightChangeFeedback : Feedback
    {
        [SerializeField] private Volume volume;
        
        [SerializeField] private float waitTime = 2f;
        [SerializeField] private float defaultValue = 0;
        
        [Header("End")]
        [SerializeField, Range(0, 1)] private float endValue = 1f;
        [SerializeField] private float endDuration = 0.25f;
        [SerializeField] private Ease endEase = Ease.Linear;
        
        [Header("Return")]
        [SerializeField] private float returnDuration = 0.25f;
        [SerializeField] private Ease returnEase = Ease.Linear;
        

        private Sequence _seq;

        public override void PlayFeedback()
        {
            _seq?.Kill();
            _seq = DOTween.Sequence();
            _seq.Append(DOTween.To(() => volume.weight, x => volume.weight = x, endValue, endDuration).SetEase(endEase));
            _seq.AppendInterval(waitTime);
            _seq.Append(DOTween.To(() => volume.weight, x => volume.weight = x, defaultValue, returnDuration).SetEase(returnEase));
            _seq.SetUpdate(true);
        }

        public override void StopFeedback()
        {
            _seq?.Kill();
            volume.weight = defaultValue;
        }
    }
}
