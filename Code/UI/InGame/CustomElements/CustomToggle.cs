using System;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Code.UI.InGame.CustomElements
{
    public class CustomToggle : Toggle, IActivable, IFocusable
    {
        public Action<bool> Activated { get; set; }
        public Action Focused { get; set; }
        
        private UIViewElement _element;
        protected override void Awake()
        {
            base.Awake();
            _element = GetComponent<UIViewElement>();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            Focused?.Invoke();
            _element.AddState(UIStringKeys.FocusKey).Forget();
            _element.PlayEffect(UIStringKeys.FocusKey).Forget();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            _element.RemoveState(UIStringKeys.FocusKey).Forget();
            _element.PlayEffect(UIStringKeys.DefocusKey).Forget();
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
