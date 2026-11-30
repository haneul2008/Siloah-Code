using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using DG.Tweening;
using Feedbacks.Contexts;
using UnityEngine;
using DependencyInjection.Runtime;

namespace Feedbacks
{
    public class BlackoutFeedback : Feedback<FeedbackContext>
    {
        [Inject] private ShaderPropertyManagerSO propertyManager;
        [SerializeField] private PropertyDataSO isDeadProperty;
        [SerializeField] private PropertyDataSO deadColorProperty;
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private float duration;
        
        private MaterialPropertyBlock _propertyBlock;
        private Tween _blinkTween;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
        }

        public override void PlayFeedback()
        {
            _blinkTween?.Kill();
            SetDead(1);
            _blinkTween = DOTween.To(() => Color.white, SetColor, new Color(0.55f,0.55f,0.55f), duration);
        }
        
        private void SetDead(int value) => propertyManager.SetProperty(targetRenderer, _propertyBlock, isDeadProperty, value);
        private void SetColor(Color value) => propertyManager.SetProperty(targetRenderer, _propertyBlock, deadColorProperty, value);

        public override void StopFeedback()
        {
            _blinkTween?.Kill();
        }
    }
}
