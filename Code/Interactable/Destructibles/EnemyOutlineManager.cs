using System.Collections.Generic;
using Code.Battlefield;
using Code.Entities;
using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using EventSystem;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Interactable.Destructibles
{
    [Provide(typeof(EnemyOutlineManager))]
    public class EnemyOutlineManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private PropertyDataSO useOutlinePropertyData;
        [SerializeField] private PropertyDataSO outlineColorPropertyData;

        [Inject] private BattlefieldManager _battlefieldManager;

        private readonly Dictionary<BattlefieldDataSO, List<EnemyUpgradeTotem>> _fieldTotems = new();
        private readonly HashSet<Entity> _outlinedEnemies = new();

        private void Awake()
        {
            combatChannel.AddListener<StartBattlefieldEvent>(HandleStartBattlefield);
            _battlefieldManager?.OnSpawnEnemyEvent.AddListener(HandleSpawnEnemy);
        }

        private void OnDestroy()
        {
            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleStartBattlefield);

            if (_battlefieldManager != null)
                _battlefieldManager.OnSpawnEnemyEvent.RemoveListener(HandleSpawnEnemy);

            ClearOutlines();
        }

        public void Register(EnemyUpgradeTotem totem)
        {
            if (totem == null || totem.TargetFieldData == null) return;

            if (!_fieldTotems.TryGetValue(totem.TargetFieldData, out var totems))
            {
                totems = new List<EnemyUpgradeTotem>();
                _fieldTotems.Add(totem.TargetFieldData, totems);
            }

            if (totems.Contains(totem)) return;

            totems.Add(totem);

            if (_battlefieldManager != null && IsCurrentBattlefieldTotem(totem))
                RefreshCurrentBattlefield();
        }

        public void Unregister(EnemyUpgradeTotem totem)
        {
            if (totem == null || totem.TargetFieldData == null) return;

            bool affectsCurrentBattlefield =
                _battlefieldManager != null &&
                totem.TargetFieldData == _battlefieldManager.CurrentBattleFieldData;

            if (!_fieldTotems.TryGetValue(totem.TargetFieldData, out var totems) ||
                !totems.Remove(totem)) return;

            if (totems.Count == 0)
                _fieldTotems.Remove(totem.TargetFieldData);

            if (affectsCurrentBattlefield)
                RefreshCurrentBattlefield();
        }

        private void HandleStartBattlefield(StartBattlefieldEvent evt)
        {
            RefreshCurrentBattlefield();
        }

        private void HandleSpawnEnemy(Entity enemy)
        {
            ApplyOutline(enemy, FindCurrentTotem());
        }

        private void HandleEnemyDeath(Entity enemy)
        {
            DisableOutline(enemy);
        }

        private void RefreshCurrentBattlefield()
        {
            ClearOutlines();

            var enemies = _battlefieldManager.CurrentBattleFieldEnemies;
            if (enemies == null) return;

            EnemyUpgradeTotem currentTotem = FindCurrentTotem();

            foreach (var enemy in enemies)
            {
                ApplyOutline(enemy, currentTotem);
            }
        }

        private EnemyUpgradeTotem FindCurrentTotem()
        {
            BattlefieldDataSO currentFieldData = _battlefieldManager.CurrentBattleFieldData;

            if (currentFieldData == null ||
                !_fieldTotems.TryGetValue(currentFieldData, out var currentFieldTotems))
                return null;

            for (int i = currentFieldTotems.Count - 1; i >= 0; i--)
            {
                EnemyUpgradeTotem totem = currentFieldTotems[i];

                if (totem == null)
                {
                    currentFieldTotems.RemoveAt(i);
                    continue;
                }

                if (totem.isActiveAndEnabled && !totem.IsDead)
                    return totem;
            }

            if (currentFieldTotems.Count == 0)
                _fieldTotems.Remove(currentFieldData);

            return null;
        }

        private bool IsCurrentBattlefieldTotem(EnemyUpgradeTotem totem)
        {
            return totem.isActiveAndEnabled &&
                   !totem.IsDead &&
                   totem.TargetFieldData == _battlefieldManager.CurrentBattleFieldData;
        }

        private void ApplyOutline(Entity enemy, EnemyUpgradeTotem totem)
        {
            if (enemy == null || enemy.IsDead || totem == null)
            {
                DisableOutline(enemy);
                return;
            }

            var propertyModule = enemy.GetModule<ShaderPropertyModule>();
            if (propertyModule == null) return;

            propertyModule.SetValue(useOutlinePropertyData, 1);
            propertyModule.SetValue(outlineColorPropertyData, totem.OutlineColor);

            enemy.OnDeadEvent.RemoveListener(HandleEnemyDeath);
            enemy.OnDeadEvent.AddListener(HandleEnemyDeath);
            _outlinedEnemies.Add(enemy);
        }

        private void DisableOutline(Entity enemy)
        {
            if (enemy == null) return;

            enemy.OnDeadEvent.RemoveListener(HandleEnemyDeath);
            _outlinedEnemies.Remove(enemy);

            var propertyModule = enemy.GetModule<ShaderPropertyModule>();
            if (propertyModule == null) return;

            propertyModule.SetValue(useOutlinePropertyData, 0);
            propertyModule.SetValue(outlineColorPropertyData, Color.white);
        }

        private void ClearOutlines()
        {
            if (_outlinedEnemies.Count == 0) return;

            var enemies = new List<Entity>(_outlinedEnemies);
            foreach (var enemy in enemies)
            {
                DisableOutline(enemy);
            }
        }
    }
}
