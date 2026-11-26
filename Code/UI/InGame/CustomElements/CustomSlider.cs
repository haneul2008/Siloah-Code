using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements
{
    [RequireComponent(typeof(UIViewElement))]
    public class CustomSlider : Slider, ICancelHandler, ISubmitHandler, IFocusable, IActivable
    {
        private UIViewElement _element;
        public Action Focused { get; set; }
        public Action<bool> Activated { get; set; }
        public Action OnCancelFocus;
        public Action OnDefocus;
        protected override void Awake()
        {
            base.Awake();
            _element = GetComponent<UIViewElement>();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            _element.AddState(UIStringKeys.FocusKey).Forget();
            _element.PlayEffect(UIStringKeys.FocusKey).Forget();
            Focused?.Invoke();
        }

        public void OnCancel(BaseEventData eventData)
        {
            OnCancelFocus?.Invoke();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            _element.RemoveState(UIStringKeys.FocusKey).Forget();
            _element.PlayEffect(UIStringKeys.DefocusKey).Forget();
            OnDefocus?.Invoke();
        }

        public void OnSubmit(BaseEventData eventData)
        {
            _element.RemoveState(UIStringKeys.FocusKey).Forget();
            _element.PlayEffect(UIStringKeys.DefocusKey).Forget();
            OnDefocus?.Invoke();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            Activated?.Invoke(true);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Activated?.Invoke(false);
        }
    }
}
