using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using DG.Tweening;
using Feedbacks.Contexts;
using UnityEngine;
using DependencyInjection.Runtime;

namespace Feedbacks
{
    public class BlinkFeedback : Feedback<FeedbackContext>
    {
        [Inject] private ShaderPropertyManagerSO propertyManager;
        [SerializeField] private PropertyDataSO blinkProperty;
        [SerializeField] private PropertyDataSO blinkColorProperty;
        [SerializeField] private Color primaryBlinkColor = Color.white;
        [SerializeField] private SpriteRenderer targetRenderer;
        
        [Header("Value")]
        [SerializeField, Min(0f)] private float duration = 0.12f;
        [SerializeField] private bool useSecondaryFlash;
        [SerializeField, Min(0f)] private float secondaryFlashDelay = 0.025f;
        [SerializeField, Min(0f)] private float secondaryFlashDuration = 0.055f;
        [SerializeField, Range(0f, 1f)] private float secondaryFlashIntensity = 0.72f;
        
        private MaterialPropertyBlock _propertyBlock;
        private Tween _blinkTween;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
        }

        public override void PlayFeedback()
        {
            _blinkTween?.Kill();
            SetHit(1f);

            Sequence sequence = DOTween.Sequence().SetUpdate(true)
                .AppendInterval(duration);

            if (useSecondaryFlash)
            {
                sequence.AppendCallback(() => SetHit(0f))
                    .AppendInterval(secondaryFlashDelay)
                    .AppendCallback(() => SetHit(secondaryFlashIntensity))
                    .AppendInterval(secondaryFlashDuration);
            }

            _blinkTween = sequence
                .AppendCallback(() => SetHit(0f))
                .OnKill(() => SetHit(0f));
        }
        
        private void SetHit(float intensity)
        {
            float clampedIntensity = Mathf.Clamp01(intensity);

            if (clampedIntensity > 0f && blinkColorProperty != null)
            {
                Color appliedColor = primaryBlinkColor * clampedIntensity;
                appliedColor.a = primaryBlinkColor.a;
                propertyManager.SetProperty(targetRenderer, _propertyBlock, blinkColorProperty, appliedColor);
            }

            propertyManager.SetProperty(
                targetRenderer,
                _propertyBlock,
                blinkProperty,
                clampedIntensity > 0f ? 1 : 0);
        }
        
        public override void StopFeedback()
        {
            _blinkTween?.Kill();
            SetHit(0f);
        }

        private void OnDestroy() => _blinkTween?.Kill();
    }
}
