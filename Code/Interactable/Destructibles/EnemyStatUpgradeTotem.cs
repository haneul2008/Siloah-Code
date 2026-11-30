using System.Collections.Generic;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Players;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Interactable.Destructibles
{
    public class EnemyStatUpgradeTotem : EnemyUpgradeTotem
    {
        [Header("Enemy section")]
        [SerializeField] private StatSO upgradeStatData;
        [SerializeField] private float upgradeValue;

        [Header("Player section")]
        [SerializeField] private float userUpgradeValue;
        [SerializeField] private string userUpgradeDescription;
        [Inject] private Player _player;
        
        protected override void AfterInitialize()
        {
            base.AfterInitialize();
            
            combatChannel.AddListener<CombatEndEvent>(HandleEndBattleField);
        }

        protected override void OnDestroy()
        {
            combatChannel.RemoveListener<CombatEndEvent>(HandleEndBattleField);
            base.OnDestroy();
        }
        
        private void HandleEndBattleField(CombatEndEvent evt)
        { 
            CancelStatUpgrade(_player, upgradeStatData);
        }

        protected override void ShowDescription(string desc)
        {
            desc = $"{desc} {upgradeStatData.DisplayName} 증가";
            base.ShowDescription(desc);
        }

        protected override void ApplyUpgrade(IReadOnlyList<Enemy> targetEnemies)
        {
            if (targetEnemies == null) return;
            
            foreach (var enemy in targetEnemies)
            {
                // Pooled enemies can retain this totem's modifier from their previous life.
                CancelStatUpgrade(enemy, upgradeStatData);
                ApplyStatUpgrade(enemy, upgradeStatData, upgradeValue);
            }
        }

        protected override void CancelUpgrade(IReadOnlyList<Enemy> targetEnemies)
        {
            if (targetEnemies == null) return;
            
            foreach (var enemy in targetEnemies)
            {
                CancelStatUpgrade(enemy, upgradeStatData);
            }
            
            ApplyStatUpgrade(_player, upgradeStatData, userUpgradeValue);
            ShowDescription(userUpgradeDescription);
        }

        private void ApplyStatUpgrade(ModuleOwner owner, StatSO stat, float value)
        {
            EntityStatCompo statCompo = owner.GetModule<EntityStatCompo>();
            if (!OnValidStatCompo(statCompo, owner)) return;

            statCompo.AddModifier(stat, this, value);
        }
        
        private void CancelStatUpgrade(ModuleOwner owner, StatSO stat)
        {
            EntityStatCompo statCompo = owner.GetModule<EntityStatCompo>();
            if (!OnValidStatCompo(statCompo, owner)) return;

            statCompo.RemoveModifier(stat, this);
        }
        
        private bool OnValidStatCompo(EntityStatCompo statCompo, ModuleOwner owner)
        {
            if (statCompo == null)
            {
#if UNITY_EDITOR
                Debug.LogWarning($"stat component is not fount: {owner.name}");
#endif
                return false;
            }

            return true;
        }
    }
}
