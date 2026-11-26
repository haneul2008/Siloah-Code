using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Enemies.Core.BossSystem;
using Code.Setting;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;

namespace Code.UI.InGame.Models
{
    public enum EnemyUIProperty
    {
        CurrentBoss,
        BossMaxHealth,
        BossCurrentHealth,
        Bosses,
        BossHealthChanged,
        BossUIVisible,
        BossNameChanged,
    }

    public sealed class BossHealthState
    {
        public Boss Boss { get; }
        public int MaxHealth { get; internal set; }
        public int CurrentHealth { get; internal set; }
        public string DisplayName { get; internal set; }
        internal string NameKey { get; }
        internal HealthModule Health { get; }
        internal UnityAction<int, int> HealthChangedHandler { get; set; }

        internal BossHealthState(Boss boss, HealthModule health)
        {
            Boss = boss;
            Health = health;
            MaxHealth = health.MaxHealth;
            CurrentHealth = health.CurrentHealth;
            NameKey = boss.EnemyData?.enemyName ?? string.Empty;
            DisplayName = LocalizationService.Get(NameKey, NameKey);
        }
    }

    public class EnemyModel : ModelBase
    {
        [SerializeField] private GameEventChannelSO bossChannel;
        [SerializeField] private GameEventChannelSO settingChannel;

        private readonly Dictionary<Boss, BossHealthState> _bosses = new();
        private readonly List<Boss> _removedBosses = new();

        public IReadOnlyCollection<BossHealthState> Bosses => _bosses.Values;
        public bool IsBossUIVisible => GetProperty<bool>(EnemyUIProperty.BossUIVisible);

        protected override void Initialize()
        {
            base.Initialize();
            SetProperty(EnemyUIProperty.Bosses, Bosses);
            SetProperty(EnemyUIProperty.BossUIVisible, false);
            bossChannel.AddListener<BossActiveEvent>(HandleBossActive);
            bossChannel.AddListener<BossCutSceneEndEvent>(HandleBossCutSceneEnd);
            bossChannel.AddListener<BossStageEndEvent>(HandleBossStageEnd);
            if (settingChannel != null)
                settingChannel.AddListener<LanguageChangeEvent>(HandleLanguageChange);
        }

        private void HandleBossActive(BossActiveEvent evt)
        {
            var boss = evt.boss;
            if (boss == null || _bosses.ContainsKey(boss)) return;
            var health = boss.GetModule<HealthModule>();
            if (health == null || health.CurrentHealth <= 0) return;

            var state = new BossHealthState(boss, health);
            state.HealthChangedHandler = (current, max) => HandleBossHealthChange(state, current, max);
            _bosses.Add(boss, state);
            health.OnHealthChangeEvent.AddListener(state.HealthChangedHandler);
            NotifyProperty(EnemyUIProperty.Bosses);
            SetProperty(EnemyUIProperty.BossUIVisible, true);
        }

        private void HandleBossHealthChange(BossHealthState state, int current, int max)
        {
            state.MaxHealth = max;
            state.CurrentHealth = current;
            SetProperty(EnemyUIProperty.BossHealthChanged, state, true);
            if (current <= 0)
                RemoveBoss(state.Boss);
        }

        private void HandleBossCutSceneEnd(BossCutSceneEndEvent evt)
        {
            SetProperty(EnemyUIProperty.BossUIVisible, _bosses.Count > 0);
        }

        private void HandleLanguageChange(LanguageChangeEvent evt)
        {
            foreach (var state in _bosses.Values)
            {
                state.DisplayName = LocalizationService.Get(state.NameKey, state.NameKey);
                SetProperty(EnemyUIProperty.BossNameChanged, state, true);
            }
        }

        private void HandleBossStageEnd(BossStageEndEvent evt)
        {
            ClearBosses();
            NotifyProperty(EnemyUIProperty.Bosses);
        }

        private void Update()
        {
            _removedBosses.Clear();
            foreach (var pair in _bosses)
            {
                if (pair.Key == null || pair.Value.Health == null)
                    _removedBosses.Add(pair.Key);
            }

            foreach (var boss in _removedBosses)
                RemoveBoss(boss);
        }

        private void RemoveBoss(Boss boss)
        {
            if (!_bosses.TryGetValue(boss, out var state)) return;
            Unsubscribe(state);
            _bosses.Remove(boss);
            if (_bosses.Count == 0)
                SetProperty(EnemyUIProperty.BossUIVisible, false);
            NotifyProperty(EnemyUIProperty.Bosses);
        }

        private static void Unsubscribe(BossHealthState state)
        {
            if (state.Health != null)
                state.Health.OnHealthChangeEvent.RemoveListener(state.HealthChangedHandler);
        }

        private void ClearBosses()
        {
            foreach (var state in _bosses.Values)
                Unsubscribe(state);
            _bosses.Clear();
            SetProperty(EnemyUIProperty.BossUIVisible, false);
        }

        private void OnDestroy()
        {
            bossChannel.RemoveListener<BossActiveEvent>(HandleBossActive);
            bossChannel.RemoveListener<BossCutSceneEndEvent>(HandleBossCutSceneEnd);
            bossChannel.RemoveListener<BossStageEndEvent>(HandleBossStageEnd);
            if (settingChannel != null)
                settingChannel.RemoveListener<LanguageChangeEvent>(HandleLanguageChange);
            ClearBosses();
        }
    }
}
