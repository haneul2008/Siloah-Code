using System;
using Code.Combat;
using Code.Enemies.Core.BossSystem;
using EventSystem;
using UnityEngine;

namespace Code.UI.InGame.Models
{
    public enum EnemyUIProperty
    {
        CurrentBoss,
        BossMaxHealth,
        BossCurrentHealth,
    }

    public class EnemyModel : ModelBase
    {
        [SerializeField] private GameEventChannelSO bossChannel;

        #region Property

        public Boss CurrentBoss
        {
            get => GetProperty<Boss>(EnemyUIProperty.CurrentBoss);
            set => SetProperty(EnemyUIProperty.CurrentBoss, value);
        }

        public int BossMaxHealth
        {
            get => GetProperty<int>(EnemyUIProperty.BossMaxHealth);
            set => SetProperty(EnemyUIProperty.BossMaxHealth, value);
        }

        public int BossCurrentHealth
        {
            get => GetProperty<int>(EnemyUIProperty.BossCurrentHealth);
            set => SetProperty(EnemyUIProperty.BossCurrentHealth, value);
        }

        #endregion

        private HealthModule _bossHealthModule;

        protected override void Initialize()
        {
            base.Initialize();
            BossMaxHealth = 100;
            BossCurrentHealth = 0;

            bossChannel.AddListener<BossStageStartEvent>(HandleBossStageStart);
        }

        private void OnDestroy()
        {
            bossChannel.RemoveListener<BossStageStartEvent>(HandleBossStageStart);
            if (_bossHealthModule != null)
                _bossHealthModule.OnHealthChangeEvent.RemoveListener(HandleBossHealthChange);
        }

        private void HandleBossStageStart(BossStageStartEvent obj)
        {
            if (_bossHealthModule != null)
                _bossHealthModule.OnHealthChangeEvent.RemoveListener(HandleBossHealthChange);
            
            CurrentBoss = obj.boss;
            _bossHealthModule = CurrentBoss.GetModule<HealthModule>();
            BossMaxHealth = _bossHealthModule.MaxHealth;
            BossCurrentHealth = _bossHealthModule.CurrentHealth;

            _bossHealthModule.OnHealthChangeEvent.AddListener(HandleBossHealthChange);
        }

        private void HandleBossHealthChange(int cur, int max)
        {
            BossCurrentHealth = cur;
            BossMaxHealth = max;
        }
    }
}