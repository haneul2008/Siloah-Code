using System;
using Code.Modules;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Code.Utility.Properties.Shaders
{
    public class ShaderPropertyModule : BaseShaderPropertyChanger, IModule
    {
        private ModuleOwner _owner;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            InitPropertyBlock();
        }
        
        public TweenerCore<int, int, NoOptions> SetValueTo(PropertyDataSO propertyData, int endValue, float duration, Action onComplete = null)
            => DOTween.To(() => GetValue<int>(propertyData),
                value => SetValue(propertyData, value),
                endValue, duration). OnComplete(() => onComplete?.Invoke());
        
        public TweenerCore<float, float, FloatOptions> SetValueTo(PropertyDataSO propertyData, float endValue, float duration, Action onComplete = null)
            => DOTween.To(() => GetValue<float>(propertyData),
                value => SetValue(propertyData, value),
                endValue, duration). OnComplete(() => onComplete?.Invoke());
        
        public TweenerCore<Color, Color, ColorOptions> SetValueTo(PropertyDataSO propertyData, Color endValue, float duration, Action onComplete = null)
            => DOTween.To(() => GetValue<Color>(propertyData),
                value => SetValue(propertyData, value),
                endValue, duration). OnComplete(() => onComplete?.Invoke());
        
        public TweenerCore<Vector4, Vector4, VectorOptions> SetValueTo(PropertyDataSO propertyData, Vector4 endValue, float duration, Action onComplete = null)
            => DOTween.To(() => GetValue<Vector4>(propertyData),
                value => SetValue(propertyData, value),
                endValue, duration). OnComplete(() => onComplete?.Invoke());
    }
}