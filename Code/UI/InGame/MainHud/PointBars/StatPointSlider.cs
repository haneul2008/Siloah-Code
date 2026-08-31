using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.PointBars
{
    public class StatPointSlider : StatPointBar
    {
        [SerializeField] protected Slider mainSlider;
        [SerializeField] protected Slider subSlider;
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private TextMeshProUGUI maxValueText;

        private Graphic _mainSliderGraphic;
        private Graphic _subSliderGraphic;

        private void Awake()
        {
            _mainSliderGraphic =  mainSlider.GetComponent<Graphic>();
            _subSliderGraphic = subSlider.GetComponent<Graphic>();
        }

        public override void SetMaxValue(int value)
        {
            mainSlider.maxValue = value;
            maxValueText.text = $"/{value}";
            // mainSlider.value = value;

            subSlider.maxValue = value;
        }

        public override void SetValue(int value)
        {
            valueText.text = value.ToString();
            base.SetValue(value);
        }

        protected override void SetMainSliderValue(int value)
        {
            mainSlider.value = value;
        }

        protected override Tweener SetSubSliderValue(int value)
        {
            var prev = subSlider.value;
            return DOVirtual.Float(prev, value, duration, e => subSlider.value = e);
        }

        protected override void SetSubSliderValueInstant(int value)
        {
            subSlider.value = value;
        }

        public override void SetMainSliderColor(Color color)
        {
            if(_mainSliderGraphic) _mainSliderGraphic.color = color;
            else mainSlider.fillRect.GetComponent<Graphic>().color = color;
        }

        public override void SetSubSliderColor(Color color)
        {
            if(_subSliderGraphic) _subSliderGraphic.color = color;
            subSlider.fillRect.GetComponent<Graphic>().color = color;
        }
    }
}
