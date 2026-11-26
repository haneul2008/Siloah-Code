using System;
using Code.UI.InGame.CustomElements;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.MainHud.PointBars
{
    public class StatPointMeter : StatPointBar
    {
        [SerializeField] protected Image meterImage;
        [SerializeField] protected Material material;
        [SerializeField] protected CustomMeter meter;
        private Material _material;


        private const string LiquidColorPropertyName = "_Liquid_Color";
        private const string ShadeColorPropertyName = "_Shade_Color";

        private int? _liquidColorPropertyId;
        private int? _shadeColorPropertyId;

        public int LiquidColorPropertyId
        {
            get
            {
                if (!_liquidColorPropertyId.HasValue)
                    _liquidColorPropertyId = Shader.PropertyToID(LiquidColorPropertyName);
                return _liquidColorPropertyId.Value;
            }
        }

        public int ShadeColorPropertyId
        {
            get
            {
                if (!_shadeColorPropertyId.HasValue)
                    _shadeColorPropertyId = Shader.PropertyToID(ShadeColorPropertyName);
                return _shadeColorPropertyId.Value;
            }
        }

        private float _maxValue;

        private void Awake()
        {
            InitializeMaterial();
        }

        private void InitializeMaterial()
        {
            if (_material != null) return;

            _material = new Material(material);
            meterImage.material = _material;
        }

        public override void SetMaxValue(int value)
        {
            _maxValue = value;
        }

        protected override void SetMainSliderValue(int value)
        {
            meter.Value = value / _maxValue;
        }
        
        public void SetColors(Color[] newColors)
        {
            InitializeMaterial();
            _material.SetColor(LiquidColorPropertyId, newColors[0]);
            _material.SetColor(ShadeColorPropertyId, newColors[1]);
            
            // meterImage.SetMaterialDirty();
        }

        public Color[] GetColors()
        {
            InitializeMaterial();
            var liquidColor = _material.GetColor(LiquidColorPropertyId);
            var shadeColor = _material.GetColor(ShadeColorPropertyId);
            
            return new []{liquidColor, shadeColor};
        }
    }
}
