using System.Collections.Generic;
using System.Linq;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame
{
    public abstract class UISection : MonoBehaviour
    {
        [SerializeField] private UIViewElement uiViewElement;
        [SerializeField] private bool changeInteractable = false;
        public abstract Selectable FirstSelectable { get; }
        protected List<Selectable> Selectables = new List<Selectable>();
        private void Awake()
        {
            Selectables = GetComponentsInChildren<Selectable>().ToList();
            InitializeSection();
        }

        protected virtual void InitializeSection()
        {
        }

        protected void AddSelectable(Selectable selectable) => Selectables.Add(selectable);
        protected void RemoveSelectable(Selectable selectable) => Selectables.Remove(selectable);

        public virtual void InitializeView()
        {
        }

        public virtual async UniTask SetFocus(bool value)
        {
            if (changeInteractable)
            {
                foreach (var selectable in Selectables)
                {
                    selectable.interactable = value;
                }
            }

            if (value)
            {
                FirstSelectable?.Select();
                uiViewElement.PlayEffect(UIStringKeys.FocusKey).Forget();
                await uiViewElement.AddState(UIStringKeys.FocusKey);
            }
            else
            {
                uiViewElement.PlayEffect(UIStringKeys.DefocusKey).Forget();
                await uiViewElement.RemoveState(UIStringKeys.FocusKey);
            }
        }
    }
}