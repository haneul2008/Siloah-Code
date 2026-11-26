using System;
using System.Collections.Generic;
using Code.Enemies.Core.BossSystem;
using Code.UI.InGame.Models;
using Code.UI.Interface;
using Code.UI.Visual;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.UI.InGame.MainHud.Enemy
{
    public class BossVitalView : ViewBase
    {
        [SerializeField] private Canvas canvas;
        [SerializeField] private UIViewElement element;
        [SerializeField] private BossHealthBar[] healthBars = Array.Empty<BossHealthBar>();

        private readonly Dictionary<BossDataSO, BossHealthBar> _targetBossHealthBars = new();
        private readonly Dictionary<Boss, BossHealthBar> _bossHealthBars = new();
        private readonly HashSet<Boss> _activeBosses = new();
        private readonly List<Boss> _removedBosses = new();
        private int _visibilityVersion;
        private bool _isVisible;

        protected override List<IUIBindable> InitializeBindables()
        {
            _targetBossHealthBars.Clear();
            foreach (var bar in healthBars)
            {
                if (bar == null) continue;
                bar.Initialize();
                bar.SetVisible(false);

                if (bar.TargetBoss != null)
                    _targetBossHealthBars.TryAdd(bar.TargetBoss, bar);
            }
            canvas.enabled = false;
            return base.InitializeBindables();
        }

        protected override void HandleBinding(Enum key, object value)
        {
            base.HandleBinding(key, value);
            switch (key)
            {
                case EnemyUIProperty.Bosses when value is IReadOnlyCollection<BossHealthState> bosses:
                    SynchronizeHealthBars(bosses);
                    break;
                case EnemyUIProperty.BossHealthChanged when value is BossHealthState state:
                    if (_bossHealthBars.TryGetValue(state.Boss, out var bar))
                        BindHealth(bar, state);
                    break;
                case EnemyUIProperty.BossNameChanged when value is BossHealthState namedState:
                    if (_bossHealthBars.TryGetValue(namedState.Boss, out var namedBar))
                        namedBar.SetName(namedState.DisplayName);
                    break;
                case EnemyUIProperty.BossUIVisible when value is bool visible:
                    _isVisible = visible;
                    if (visible)
                        Show();
                    else
                        Hide().Forget();
                    break;
            }
        }

        private void SynchronizeHealthBars(IReadOnlyCollection<BossHealthState> bosses)
        {
            _activeBosses.Clear();
            foreach (var state in bosses)
                _activeBosses.Add(state.Boss);

            _removedBosses.Clear();
            foreach (var pair in _bossHealthBars)
            {
                if (!_activeBosses.Contains(pair.Key))
                    _removedBosses.Add(pair.Key);
            }

            foreach (var boss in _removedBosses)
            {
                // Keep the last bar visible until the canvas hide animation finishes.
                if (bosses.Count > 0)
                    _bossHealthBars[boss].SetVisible(false);
                _bossHealthBars.Remove(boss);
            }

            foreach (var state in bosses)
            {
                if (!_bossHealthBars.TryGetValue(state.Boss, out var bar))
                {
                    bar = GetAvailableHealthBar(state.Boss);
                    if (bar == null)
                    {
                        Debug.LogWarning("[BossVitalView] Not enough Health Bars assigned in the Inspector.", this);
                        continue;
                    }
                    _bossHealthBars.Add(state.Boss, bar);
                    BindHealth(bar, state);
                    bar.SetName(state.DisplayName);
                }
                bar.SetVisible(true);
            }

            if (bosses.Count > 0)
            {
                foreach (var bar in healthBars)
                {
                    if (bar != null && !_bossHealthBars.ContainsValue(bar))
                        bar.SetVisible(false);
                }
            }

            if (_isVisible && _bossHealthBars.Count > 0)
                Show();
        }

        private BossHealthBar GetAvailableHealthBar(Boss boss)
        {
            if (boss.EnemyData is BossDataSO bossData
                && _targetBossHealthBars.TryGetValue(bossData, out var targetBar)
                && targetBar != null
                && !_bossHealthBars.ContainsValue(targetBar))
                return targetBar;

            foreach (var bar in healthBars)
            {
                if (bar != null && !_bossHealthBars.ContainsValue(bar))
                    return bar;
            }
            return null;
        }

        private static void BindHealth(BossHealthBar bar, BossHealthState state)
        {
            bar.SetHealth(state.CurrentHealth, state.MaxHealth);
        }

        private void Show()
        {
            ++_visibilityVersion;
            canvas.enabled = true;
            foreach (var bar in _bossHealthBars.Values)
                bar.SetVisible(true);
            element.AddState(UIStringKeys.ShowKey).Forget();
        }

        private async UniTask Hide()
        {
            int version = ++_visibilityVersion;
            bool cancelled = await element.RemoveState(UIStringKeys.ShowKey)
                .AttachExternalCancellation(this.GetCancellationTokenOnDestroy())
                .SuppressCancellationThrow();
            if (cancelled || version != _visibilityVersion) return;

            canvas.enabled = false;
            foreach (var bar in healthBars)
            {
                if (bar != null)
                    bar.SetVisible(false);
            }
        }
    }
}
