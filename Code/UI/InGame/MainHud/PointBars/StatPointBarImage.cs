using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.PointBars
{
    public class StatPointBarImage : StatPointBar
    {
        [SerializeField] protected Image mainSlider;
        // [SerializeField] protected Image mainSliderOverlay;
        [SerializeField] protected Image subSlider;
        // [SerializeField] protected Image subSliderOverlay;
        [SerializeField] private float maxFill = 0.5f;
        private int _maxValue;


        public override void SetMaxValue(int value)
        {
            _maxValue = value;
            mainSlider.fillAmount = (float)Value / _maxValue * maxFill;
            subSlider.fillAmount = (float)Value / _maxValue * maxFill;
        }

        protected override void SetMainSliderValue(int value)
        {
            var target = (float)value / _maxValue * maxFill;
            mainSlider.fillAmount = target;
        }

        // protected override Tweener SetSubSliderValue(int value)
        // {
        //     float prev = subSlider.fillAmount;
        //     var target = (float)value / _maxValue * maxFill;
        //     return DOVirtual.Float(prev, target, duration, e => subSlider.fillAmount = e);
        // }
        //
        // protected override void SetSubSliderValueInstant(int value)
        // {
        //     var target = (float)value / _maxValue * maxFill;
        //     subSlider.fillAmount = target;
        // }
        //
        // public override void SetMainSliderColor(Color color)
        // {
        //     if (mainSliderOverlay != null)
        //         mainSliderOverlay.color = color;
        // }
        //
        // public override void SetSubSliderColor(Color color)
        // {
        //     if (subSliderOverlay != null)
        //         subSliderOverlay.color = color;
        // }
    }
}
