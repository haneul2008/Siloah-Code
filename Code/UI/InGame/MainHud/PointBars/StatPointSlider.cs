using Cysharp.Threading.Tasks;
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
        
        private Tweener _subSliderTween;
        private int _valueVersion;

        // private Graphic _mainSliderGraphic;
        // private Graphic _subSliderGraphic;
        //
        // private void Awake()
        // {
        //     _mainSliderGraphic =  mainSlider.GetComponent<Graphic>();
        //     _subSliderGraphic = subSlider.GetComponent<Graphic>();
        // }

        public override void SetMaxValue(int value)
        {
            mainSlider.maxValue = value;
            maxValueText.text = $"{value}";
            // mainSlider.value = value;

            subSlider.maxValue = value;
        }

        public override async void SetValue(int value)
        {
            var version = ++_valueVersion;
            valueText.text = value.ToString();
            base.SetValue(value);
            _subSliderTween?.Kill();
            await UniTask.WaitForSeconds(delay);
            if (version != _valueVersion) return;
            _subSliderTween = SetSubSliderValue(value);
        }

        protected override void SetMainSliderValue(int value)
        {
            mainSlider.value = value;
        }

        protected Tweener SetSubSliderValue(int value)
        {
            var prev = subSlider.value;
            return DOVirtual.Float(prev, value, duration, e => subSlider.value = e);
        }

        protected void SetSubSliderValueInstant(int value)
        {
            subSlider.value = value;
        }

        public override void SetValueInstant(int value)
        {
            _valueVersion = 0;
            base.SetValueInstant(value);
            _subSliderTween?.Kill();
            SetSubSliderValueInstant(value);
        }

        // public override void SetMainSliderColor(Color color)
        // {
        //     if(_mainSliderGraphic) _mainSliderGraphic.color = color;
        //     else if(mainSlider) mainSlider.fillRect.GetComponent<Graphic>().color = color;
        // }
        //
        // public override void SetSubSliderColor(Color color)
        // {
        //     if(_subSliderGraphic) _subSliderGraphic.color = color;
        //     else if (subSlider) subSlider.fillRect.GetComponent<Graphic>().color = color;
        // }
    }
}
