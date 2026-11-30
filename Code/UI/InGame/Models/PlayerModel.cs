using Code.Combat;
using Code.Players;
using Code.Souls.Core;
using Cysharp.Threading.Tasks;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.UI.InGame.Models
{
    public enum PlayerUIProperty
    {
        PlayerHealth,
        PlayerMaxHealth,
        PlayerMaxMana,
        PlayerGodMana,
        PlayerDevilMana,
        PlayerPowerMana,
    }
    public class PlayerModel : ModelBase
    {
        [Inject] private Player _player;
        private PlayerData _playerData;
        public int PlayerHealth
        {
            get => GetProperty<int>(PlayerUIProperty.PlayerHealth); 
            set => SetProperty(PlayerUIProperty.PlayerHealth, value);
        }

        public int PlayerMaxHealth
        {
            get => GetProperty<int>(PlayerUIProperty.PlayerMaxHealth);
            set => SetProperty(PlayerUIProperty.PlayerMaxHealth, value);
        }

        public int PlayerMaxMana
        {
            get=>GetProperty<int>(PlayerUIProperty.PlayerMaxMana);
            set => SetProperty(PlayerUIProperty.PlayerMaxMana, value);
        }

        public int PlayerGodMana
        {
            get => GetProperty<int>(PlayerUIProperty.PlayerGodMana);
            set => SetProperty(PlayerUIProperty.PlayerGodMana, value);
        }

        public int PlayerDevilMana
        {
            get => GetProperty<int>(PlayerUIProperty.PlayerDevilMana);
            set => SetProperty(PlayerUIProperty.PlayerDevilMana, value);
        }
        
        public int PlayerPowerMana
        {
            get => GetProperty<int>(PlayerUIProperty.PlayerPowerMana);
            set => SetProperty(PlayerUIProperty.PlayerPowerMana, value);
        }

        protected override async void Initialize()
        {
            base.Initialize();
            if (_player == null) return;

            await UniTask.WaitForEndOfFrame();
            _playerData = _player.PlayerData;
            if (_playerData == null)
            {
                Debug.LogError("[PlayerModel] PlayerData is null.");
                return;
            }

            PlayerMaxHealth = _playerData.MaxHealthValue;
            PlayerHealth = _playerData.HealthValue;
            _playerData.OnPlayerHealthChanged += HandleHealthChange;
            
            PlayerMaxMana = _playerData.MaxManaValue;
            
            PlayerGodMana = _playerData.GodManaValue;
            _playerData.AddManaChangeListener(SoulType.GOD, HandleGodManaChange);

            PlayerDevilMana = _playerData.DevilManaValue;
            _playerData.AddManaChangeListener(SoulType.DEVIL, HandleDevilManaChange);

            PlayerPowerMana = _playerData.HybridManaValue;
            _playerData.AddManaChangeListener(SoulType.HYBRID, HandlePowerManaChange);
        }

        private void HandlePowerManaChange(int current, int max)
        {
            PlayerMaxMana = max;
            PlayerPowerMana = current;
        }

        private void HandleGodManaChange(int current, int max)
        {
            PlayerMaxMana = max;
            PlayerGodMana = current;
        }

        private void HandleDevilManaChange(int current, int max)
        {
            PlayerMaxMana = max;
            PlayerDevilMana = current;
        }

        private void HandleHealthChange(int current, int max)
        {
            PlayerMaxHealth = max;
            PlayerHealth = current;
        }

        private void OnDestroy()
        {
            if (_playerData == null) return;
            _playerData.OnPlayerHealthChanged -= HandleHealthChange;
            _playerData.RemoveManaChangeListener(SoulType.GOD, HandleGodManaChange);
            _playerData.RemoveManaChangeListener(SoulType.DEVIL, HandleDevilManaChange);
        }
    }
}
