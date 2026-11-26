using System;
using System.Collections.Generic;
using Code.Souls.Core;
using Code.UI.InGame.MainHud.PointBars;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Vital
{
    public class ManaPointBars : MonoBehaviour, IUIBindable
    {
        [Header("UI Components")] 
        
        [SerializeField] private StatPointMeter mainManaBar;
        [SerializeField] private StatPointMeter subManaBar;
        // [SerializeField] private UIViewElement mainBackground;
        // [SerializeField] private UIViewElement subBackground;

        private Dictionary<PlayerUIProperty, StatPointMeter> _manaBars;
        private Dictionary<PlayerUIProperty, Color[]> _manaColors;
        private SoulType _activeSoulType = SoulType.NONE;
        private SoulType _defaultType = SoulType.GOD;

        public Enum BindKey => PlayerUIProperty.PlayerMaxMana;

        public void Initialize()
        {
            InitializeData();
        }

        private void InitializeData()
        {
            if (_manaBars != null) return;

            mainManaBar.SetBindKey(PlayerUIProperty.PlayerGodMana);
            var godManaColors = mainManaBar.GetColors();
            subManaBar.SetBindKey(PlayerUIProperty.PlayerDevilMana);
            var devilManaColors  = subManaBar.GetColors();

            _manaBars = new Dictionary<PlayerUIProperty, StatPointMeter>
            {
                { PlayerUIProperty.PlayerGodMana, mainManaBar },
                { PlayerUIProperty.PlayerDevilMana, subManaBar }
            };

            _manaColors = new Dictionary<PlayerUIProperty, Color[]>
            {
                { PlayerUIProperty.PlayerGodMana, godManaColors },
                { PlayerUIProperty.PlayerDevilMana, devilManaColors }
            };
        }

        public void Bind(object v)
        {
            if (v is not int intValue) return;

            InitializeData();

            subManaBar.SetMaxValue(intValue);
            mainManaBar.SetMaxValue(intValue);
        }

        public void SetMana(PlayerUIProperty key, int value)
        {
            if (_manaBars.TryGetValue(key, out var bar))
                bar.SetValue(value);
        }

        public void SetMainMana(SoulType t)
        {
            // if (t == _activeSoulType) return;
            // Debug.Log("Set main mana");

            if (!(_activeSoulType == SoulType.NONE && t == _defaultType) && t != _activeSoulType)
            {
                var mainVal = mainManaBar.Value;
                mainManaBar.SetValueInstant(subManaBar.Value);
                // Debug.Log($"Swapped values {mainVal} and {subManaBar.Value}");
                subManaBar.SetValueInstant(mainVal);
                (_manaBars[PlayerUIProperty.PlayerGodMana], _manaBars[PlayerUIProperty.PlayerDevilMana]) =
                    (_manaBars[PlayerUIProperty.PlayerDevilMana], _manaBars[PlayerUIProperty.PlayerGodMana]);
            }
            _activeSoulType = t;
            // UpdateBackground(t);
            UpdateBarColors(t);
        }

        // private void UpdateBackground(SoulType t)
        // {
        //     string mainKey;
        //     string subKey;
        //
        //     if (t == SoulType.GOD)
        //     {
        //         mainKey = UIStringKeys.GodKey;
        //         subKey = UIStringKeys.DevilKey;
        //     }
        //     else
        //     {
        //         mainKey = UIStringKeys.DevilKey;
        //         subKey = UIStringKeys.GodKey;
        //     }
        //
        //     mainBackground.RemoveState(subKey).Forget();
        //     mainBackground.AddState(mainKey).Forget();
        //
        //     subBackground.RemoveState(mainKey).Forget();
        //     subBackground.AddState(subKey).Forget();
        // }

        private void UpdateBarColors(SoulType t)
        {
            // Debug.Log("Setting colors");
            var mainProp = t == SoulType.GOD ? PlayerUIProperty.PlayerGodMana : PlayerUIProperty.PlayerDevilMana;
            var subProp = t == SoulType.GOD ? PlayerUIProperty.PlayerDevilMana : PlayerUIProperty.PlayerGodMana;
            if (_manaBars.TryGetValue(mainProp, out var bar))
                bar.SetColors(_manaColors[mainProp]);
            if (_manaBars.TryGetValue(subProp, out var sbar))
                sbar.SetColors(_manaColors[subProp]);
        }
    }
}