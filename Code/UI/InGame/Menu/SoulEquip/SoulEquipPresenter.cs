using Code.Skills.Core;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Cysharp.Threading.Tasks;
using EventSystem;
using Input;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulEquipPresenter : PresenterBase<SoulModel, SoulEquipView>
    {
        [SerializeField] private GameEventChannelSO uiChannel;
        [SerializeField] private UIInputSO input;
        
        public override async UniTask Initialize(ModelBase m)
        {
            await base.Initialize(m);

            view.OnSoulFocused += HandleSoulFocus;
            view.OnSoulClick += HandleSoulClick;
            view.OnOpened += HandleOpened;

            input.OnInfoPressed += HandleInfo;
            input.OnCancelPressed += HandleCancel;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            view.OnSoulFocused -= HandleSoulFocus;
            view.OnSoulClick -= HandleSoulClick;
            view.OnOpened -= HandleOpened;
            
            input.OnInfoPressed -= HandleInfo;
            input.OnCancelPressed -= HandleCancel;
        }

        private void HandleOpened()
        {
            if (model == null) return;
            model.InvokeInitialValues().Forget();
        }

        private void HandleCancel()
        {
            if (!view.IsOpen) return;
            if (view.GetSection() == SoulEquipSectionType.SoulDesc)
                view.SetSection(SoulEquipSectionType.SoulList);
            else
                uiChannel.RaiseEvent(UIEvents.SubUICancelEvent);
        }

        private void HandleInfo()
        {
            if (!view.IsOpen) return;
            if (view.GetSection() == SoulEquipSectionType.SoulList)
                view.SetSection(SoulEquipSectionType.SoulDesc);
            else
                view.SetSection(SoulEquipSectionType.SoulList);
        }

        private void HandleSoulFocus(SoulDataSO obj)
        {
            model.FocusedSoul = obj;
        }

        private void HandleSoulClick(SoulDataSO obj) => model.Equip(obj);
    }
}
