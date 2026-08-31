using System;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulDescSection : UISection, IUIBindable
    {
        [SerializeField] private SoulDescription godDescription;
        [SerializeField] private SoulDescription devilDescription;
        [SerializeField] private PointerHandler empty;
        public override Selectable FirstSelectable => empty;

        public Enum BindKey => SoulUIProperty.FocusedSoul;

        public Action OnCancel;

        public void Initialize()
        {
            empty.Pressed += HandlePressed;
        }

        private void OnDestroy()
        {
            empty.Pressed -= HandlePressed;
        }

        private void HandlePressed()
        {
            OnCancel?.Invoke();
        }

        public void Bind(object v)
        {
            if (v is not SoulDataSO soulData) return;
            if (soulData.soulType == SoulType.GOD)
                godDescription.SetSoul(soulData);
            else
                devilDescription.SetSoul(soulData);

            godDescription.gameObject.SetActive(soulData.soulType == SoulType.GOD);
            devilDescription.gameObject.SetActive(soulData.soulType == SoulType.DEVIL);
        }
    }
}