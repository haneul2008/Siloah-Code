using System;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulDescs : MonoBehaviour, IUIBindable
    {
        [SerializeField] private SoulDescription godDescription;
        [SerializeField] private SoulDescription devilDescription;

        public Enum BindKey => SoulUIProperty.FocusedSoul;

        public void Initialize()
        {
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