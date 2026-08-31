using System;
using System.Collections.Generic;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using UnityEngine;

namespace Code.UI.InGame.MainHud
{
    public class ControlReferenceView : ViewBase
    {
        [SerializeField] private ControlReference menuReference;

        private bool _hasList;

        public Action<bool> OnListChanged;

        protected override void HandleBinding(Enum key, object value)
        {
            base.HandleBinding(key, value);
            if (!Equals(key, SoulUIProperty.SoulList)) return;
            if (value is not List<SoulDataSO> list || list.Count == 0)
            {
                OnListChanged?.Invoke(false);
                menuReference.SetActive(false);
                _hasList = false;
                return;
            }

            _hasList = true;
            OnListChanged?.Invoke(true);
            menuReference.SetActive(true);
        }

        public void SetActive(bool value)
        {
            menuReference.SetActive(value && _hasList);
        }
    }
}