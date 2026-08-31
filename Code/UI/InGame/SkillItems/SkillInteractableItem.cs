using System;
using Code.Skills.Core;
using UnityEngine;

namespace Code.UI.InGame.SkillItems
{
    public class SkillInteractableItem : SkillItem
    {
        [SerializeField] private PointerHandler pointerHandler;
        public PointerHandler PointerHandler => pointerHandler;
        public Action<SkillKeyMatchData> OnFocus;

        private void Awake()
        {
            pointerHandler.Focused += HandleFocused;
        }

        private void OnDestroy()
        {
            pointerHandler.Focused -= HandleFocused;
        }

        private void HandleFocused() => OnFocus?.Invoke(SkillData);


        protected override void SetEmpty(bool empty)
        {
            pointerHandler.interactable = !empty;
        }
    }
}