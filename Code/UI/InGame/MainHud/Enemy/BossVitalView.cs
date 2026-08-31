using System;
using System.Collections.Generic;
using Code.UI.InGame.MainHud.PointBars;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Enemy
{
    public class BossVitalView : ViewBase
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private StatPointBar healthBar;

        [SerializeField] private GameEventChannelSO bossChannel;

        protected override List<IUIBindable> InitializeBindables()
        {
            var result = base.InitializeBindables();
            healthBar.SetBindKey(EnemyUIProperty.BossCurrentHealth);
            result.Add(healthBar);

            bossChannel.AddListener<BossCutSceneEndEvent>(HandleBossCutSceneEnd);
            return result;
        }

        private void OnDestroy()
        {
            bossChannel.RemoveListener<BossCutSceneEndEvent>(HandleBossCutSceneEnd);
        }

        private void HandleBossCutSceneEnd(BossCutSceneEndEvent obj)
        {
            canvas.enabled = true;
            element.AddState(UIStringKeys.ShowKey).Forget();
        }

        protected override async void HandleBinding(Enum key, object value)
        {
            base.HandleBinding(key, value);
            switch (key)
            {
                case EnemyUIProperty.BossMaxHealth:
                {
                    if (value is not int valueInt) return;
                    healthBar.SetMaxValue(valueInt);
                    break;
                }
                case EnemyUIProperty.BossCurrentHealth:
                {
                    if (value is not int valueInt) return;
                    if (valueInt > 0) return;
                    await element.RemoveState(UIStringKeys.ShowKey);
                    canvas.enabled = false;
                    break;
                }
            }
        }
    }
}