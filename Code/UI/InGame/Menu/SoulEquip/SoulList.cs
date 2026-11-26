using System;
using System.Collections.Generic;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class SoulList : MonoBehaviour, IUIBindable
    {
        [SerializeField] private SoulCellList godList;
        [SerializeField] private SoulCellList devilList;
        [SerializeField] private UltimateSkillDesc ultiSkill;

        public Enum BindKey => SoulUIProperty.SoulList;

        private SoulType _lastSoulType = SoulType.GOD;

        public Action<SoulDataSO> OnFocused;
        public Action<SoulDataSO> OnClick;


        public void Initialize()
        {
            godList.OnFocused += HandleFocused;
            godList.OnClick += HandleClick;
            devilList.OnFocused += HandleFocused;
            devilList.OnClick += HandleClick;
        }

        private void OnDestroy()
        {
            godList.OnFocused -= HandleFocused;
            godList.OnClick -= HandleClick;
            devilList.OnFocused -= HandleFocused;
            devilList.OnClick -= HandleClick;
        }

        private void HandleFocused(SoulDataSO obj)
        {
            if (obj)
                _lastSoulType = obj.soulType;
            OnFocused?.Invoke(obj);
        }

        private void HandleClick(SoulDataSO obj) => OnClick?.Invoke(obj);

        public void Bind(object v)
        {
            if (v is not List<SoulDataSO> datas) return;
            godList.SetSoulDatas(datas.FindAll(x => x.soulType == SoulType.GOD));
            devilList.SetSoulDatas(datas.FindAll(x => x.soulType == SoulType.DEVIL));
        }

        public IUIBindable[] GetListBindable()
        {
            return new IUIBindable[] { godList, devilList, ultiSkill };
        }
    }
}