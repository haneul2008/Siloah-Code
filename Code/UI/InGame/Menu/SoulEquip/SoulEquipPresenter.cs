using System.Collections.Generic;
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

            input.OnCancelPressed += HandleCancel;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            view.OnSoulFocused -= HandleSoulFocus;
            view.OnSoulClick -= HandleSoulClick;
            view.OnOpened -= HandleOpened;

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
            uiChannel.RaiseEvent(UIEvents.SubUICancelEvent);
        }

        private void HandleSoulFocus(SoulDataSO obj)
        {
            model.FocusedSoul = obj;
            // Debug.Log($"Focused : {obj} / equipped soul {model.CurrentSoulSlot[obj.soulType].TargetSoul}\n are they same? : {obj == model.CurrentSoulSlot[obj.soulType].TargetSoul}");
            if (model.CurrentSoulSlot.TryGetValue(obj.soulType, out var slot)&&
                obj == slot.TargetSoul)
            {
                // model.IsEquippedFocused[obj.soulType] = true;
                model.MutateProperty(SoulUIProperty.IsEquippedFocused, (Dictionary<SoulType, bool> mut)=>mut[obj.soulType]=true);
            }
            else 
            {
                // model.IsEquippedFocused[obj.soulType] = false;
                model.MutateProperty(SoulUIProperty.IsEquippedFocused, (Dictionary<SoulType, bool> mut)=>mut[obj.soulType]=false);
            }
        }

        private void HandleSoulClick(SoulDataSO obj) => model.Equip(obj);
    }
}