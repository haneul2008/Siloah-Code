using System;
using System.Collections.Generic;
using Code.UI.InGame.MainHud.PointBars;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Vital
{
    public class StatPointView : ViewBase
    {
        [SerializeField] private StatPointBar healthBar;
        [SerializeField] private ManaPointBars manaBars;
        [SerializeField] private StatPointBar powerManaBar;

        protected override List<IUIBindable> InitializeBindables()
        {
            var res = new List<IUIBindable>();
            powerManaBar.SetBindKey(PlayerUIProperty.PlayerPowerMana);
            healthBar.SetBindKey(PlayerUIProperty.PlayerHealth);
            res.Add(powerManaBar);
            res.Add(manaBars);
            res.Add(healthBar);
            return res;
        }

        protected override void HandleBinding(Enum key, object value)
        {
            if (value is not int intValue) return;
            switch (key)
            {
                case PlayerUIProperty.PlayerMaxHealth:
                    healthBar.SetMaxValue(intValue);
                    break;
                case PlayerUIProperty.PlayerMaxMana:
                    powerManaBar.SetMaxValue(intValue);
                    break;
                case PlayerUIProperty.PlayerGodMana:
                case PlayerUIProperty.PlayerDevilMana:
                    manaBars.SetMana((PlayerUIProperty)key, intValue);
                    break;
            }
        }
    }
}