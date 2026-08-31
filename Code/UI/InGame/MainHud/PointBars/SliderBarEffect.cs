using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.PointBars
{
    public class SliderBarEffect : MonoBehaviour
    {
        [SerializeField] private UIViewElement element;
        [SerializeField] private Slider mainSlider;
        private RectTransform _mainFillRect;
        private RectTransform _rectTransform;
        private float _currentValue;
        private Vector2 _currentAnchorMax;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            _mainFillRect = mainSlider.fillRect;
            mainSlider.onValueChanged.AddListener(HandleValueChange);
        }

        private void OnDestroy()
        {
            mainSlider.onValueChanged.RemoveListener(HandleValueChange);
        }

        private void HandleValueChange(float value)
        {
            var prev = _currentValue;
            _currentValue = value;
            var prevAnchorMax = _currentAnchorMax;
            _currentAnchorMax = _mainFillRect.anchorMax;
            if (prev <= _currentValue) return;

            prevAnchorMax.y = 1;
            _currentAnchorMax.y = 0;
            _rectTransform.anchorMin = _currentAnchorMax;
            _rectTransform.anchorMax = prevAnchorMax;
            element.EffectState(UIStringKeys.EffectKey).Forget();
        }
    }
}