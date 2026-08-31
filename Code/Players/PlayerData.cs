using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Entities;
using Code.ManaSystem;
using Code.Modules;
using Code.Players.Modules;
using Code.Souls.Core;
using EventSystem;
using UnityEngine;

namespace Code.Players
{
    public class PlayerData : MonoBehaviour, IModule
    {
        public delegate void PlayerDataValueChanged<in T>(T current, T max); //current, prev or current, max
        
        [field: SerializeField] public GameEventChannelSO PlayerChannel { get; private set; }
        public event PlayerDataValueChanged<int> OnPlayerHealthChanged;
        public event Action OnPlayerManaChanged;
        
        [field: SerializeField] public int MaxManaValue { get; private set; }
        [field: SerializeField] public int HealthValue { get; private set; }
        [field: SerializeField] public int MaxHealthValue { get; private set; }
        
        public int ComboCount => _attackComponent?.CurrentComboNumber ?? 0;
        public int GodManaValue => _manaModule?.GetSoulManaValue(SoulType.GOD) ?? 0;
        public int DevilManaValue => _manaModule?.GetSoulManaValue(SoulType.DEVIL) ?? 0;
        public int HybridManaValue => _manaModule?.GetSoulManaValue(SoulType.HYBRID) ?? 0;
        
        private Entity _player;
        private HealthModule _healthModule;
        private ManaModule _manaModule;
        private PlayerAttackComponent _attackComponent;
        
        private Dictionary<SoulType, PlayerDataValueChanged<int>> _soulManaChangeActionDict;

        public void Initialize(ModuleOwner owner)
        {
            _player = owner as Entity;

            _healthModule = owner.GetModule<HealthModule>();
            _manaModule = owner.GetModule<ManaModule>();
            _attackComponent = owner.GetModule<PlayerAttackComponent>();

            Debug.Assert(_player != null, $"owner is not player: {owner.name}");
            Debug.Assert(_healthModule != null, $"health module is not found: {owner.name}");
            Debug.Assert(_manaModule != null, $"mana module is not found: {owner.name}");
            Debug.Assert(_attackComponent != null, $"attack component is not found: {owner.name}");
            
            _soulManaChangeActionDict = new Dictionary<SoulType, PlayerDataValueChanged<int>>();

            for (int i = 0; i < (int)SoulType.END; i++)
            {
                _soulManaChangeActionDict.Add((SoulType)i, null);
            }

            _healthModule.OnHealthChangeEvent.AddListener(HandleHealthChanged);
            PlayerChannel.AddListener<PlayerAddManaEvent>(HandleAddMana);
            _manaModule.OnManaValueChanged += HandleManaValueChanged;
        }

        private void OnDestroy()
        {
            _healthModule.OnHealthChangeEvent.RemoveListener(HandleHealthChanged);
            PlayerChannel.RemoveListener<PlayerAddManaEvent>(HandleAddMana);
            _manaModule.OnManaValueChanged -= HandleManaValueChanged;
        }

        private void HandleHealthChanged(int currentValue, int maxValue)
        {
            HealthValue = currentValue;
            MaxHealthValue = maxValue;

            OnPlayerHealthChanged?.Invoke(HealthValue, MaxHealthValue);
        }

        private void HandleManaValueChanged(SoulType type, int currentValue, int maxValue)
        {
            if (_soulManaChangeActionDict.TryGetValue(type, out var action))
                action?.Invoke(currentValue, maxValue);

            OnPlayerManaChanged?.Invoke();
            MaxManaValue = maxValue;
        }

        private void HandleAddMana(PlayerAddManaEvent evt)
        {
            for (int i = 0; i < (int)SoulType.END; i++)
            {
                _manaModule.AddManaValue((SoulType)i, evt.manaAmount);
            }
        }

        public void AddManaChangeListener(SoulType type, PlayerDataValueChanged<int> handler)
        {
            if (_soulManaChangeActionDict.TryGetValue(type, out var action))
            {
                action += handler;
                _soulManaChangeActionDict[type] = action;
            }
        }
        public void RemoveManaChangeListener(SoulType type, PlayerDataValueChanged<int> handler)
        {
            if (_soulManaChangeActionDict.TryGetValue(type, out var action))
            {
                action -= handler;
                _soulManaChangeActionDict[type] = action;
            }
        }
    }
}