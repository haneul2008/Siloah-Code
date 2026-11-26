using System;
using System.Collections.Generic;
using Code.Souls.Core;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.Menu.SoulEquip
{
    public class EquipText : MonoBehaviour, IUIBindable
    {
        [SerializeField] private UIViewElement godElement;
        [SerializeField] private UIViewElement devilElement;
        public Enum BindKey => SoulUIProperty.IsEquippedFocused;

        private Dictionary<SoulType, UIViewElement> _soulList;
        private Dictionary<SoulType, bool> _isEquipped;

        public void Bind(object v)
        {
            if (v is not Dictionary<SoulType, bool> dict) return;
            CheckIfChanged(SoulType.GOD, dict);
            CheckIfChanged(SoulType.DEVIL, dict);
        }

        private void CheckIfChanged(SoulType type, Dictionary<SoulType, bool> dict)
        {
            // Debug.Log($"For {type}, is it already same? : {_isEquipped[type] == dict[type]}");
            if (_isEquipped[type] == dict[type]) return;
            // Debug.Log($"Current : {type}: {_isEquipped[type]}\nto be : {type}: {dict[type]}");
            _isEquipped[type] = dict[type];
            if (_isEquipped[type]) _soulList[type].AddState(UIStringKeys.EquipKey).Forget();
            else _soulList[type].RemoveState(UIStringKeys.EquipKey).Forget();
        }

        public void Initialize()
        {
            _isEquipped = new Dictionary<SoulType, bool>()
            {
                { SoulType.GOD, false },
                { SoulType.DEVIL, false }
            };
            _soulList = new Dictionary<SoulType, UIViewElement>()
            {
                { SoulType.GOD, godElement },
                { SoulType.DEVIL, devilElement }
            };
        }
    }
}
