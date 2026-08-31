using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements
{
    [RequireComponent(typeof(UIViewElement))]
    public class CustomSlider : Slider, ICancelHandler, ISubmitHandler
    {
        private UIViewElement _element;
        public Action OnFocus;
        public Action OnCancelFocus;
        public Action OnDefocus;
        protected override void Awake()
        {
            base.Awake();
            _element = GetComponent<UIViewElement>();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            Debug.Log("SLELCLELCLEt");
            base.OnSelect(eventData);
            _element.AddState(UIStringKeys.FocusKey).Forget();
            OnFocus?.Invoke();
        }

        public void OnCancel(BaseEventData eventData)
        {
            OnCancelFocus?.Invoke();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            _element.RemoveState(UIStringKeys.FocusKey).Forget();
            OnDefocus?.Invoke();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            _element.RemoveState(UIStringKeys.FocusKey).Forget();
            OnDefocus?.Invoke();
        }
    }
}