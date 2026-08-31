using System;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.InGame.MainHud.PointBars
{
    public abstract class StatPointBar : MonoBehaviour, IUIBindable
    {

        [SerializeField] protected Color mainColor;
        [SerializeField] protected Color subColor;
        [SerializeField] protected float delay = 0.125f;
        [SerializeField] protected float duration = 0.25f;
        public Enum BindKey { get; protected set; }
        private Tweener _subSliderTween;
        private int _valueVersion;
        private int _value;
        public int Value => _value;
        
        public void Bind(object v)
        {
            if (v is not int value) return;
            SetValue(value);
        }

        public void SetBindKey(Enum key)
        {
            Debug.Log("bind key: " + key);
            BindKey = key;
        }

        public void Initialize() { }

        public abstract void SetMaxValue(int value);

        public virtual async void SetValue(int value)
        {
            var version = ++_valueVersion;
            SetMainSliderValue(value);
            _value = value;
            _subSliderTween?.Kill();
            await UniTask.WaitForSeconds(delay);
            if (version != _valueVersion) return;
            _subSliderTween = SetSubSliderValue(value);
        }

        protected abstract void SetMainSliderValue(int value);
        protected abstract Tweener SetSubSliderValue(int value);
        protected abstract void SetSubSliderValueInstant(int value);

        public void SetValueInstant(int value)
        {
            _valueVersion = 0;
            _value = value;
            SetMainSliderValue(value);
            _subSliderTween?.Kill();
            SetSubSliderValueInstant(value);
        }

        public abstract void SetMainSliderColor(Color color);
        public abstract void SetSubSliderColor(Color color);
        public void SetSliderColors(ManaPointColors colors)
        {
            SetMainSliderColor(colors.mainColor);
            SetSubSliderColor(colors.subColor);
        }
#if UNITY_EDITOR
        private void OnValidate()
        {
            SetMainSliderColor(mainColor);
            SetSubSliderColor(subColor);
        }
#endif
    }
    [Serializable]
    public struct ManaPointColors
    {
        public Color mainColor;
        public Color subColor;
    }
}