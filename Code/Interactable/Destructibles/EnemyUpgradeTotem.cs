using System.Collections.Generic;
using Code.Battlefield;
using Code.Contexts.Combats;
using Code.Enemies.Core;
using Code.Entities;
using Code.UI.TextObjects;
using EventSystem;
using DependencyInjection.Runtime;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Interactable.Destructibles
{
    public abstract class EnemyUpgradeTotem : Destructible
    {
        public UnityEvent OnApplyUpgradeEvent;
        
        [SerializeField] protected GameEventChannelSO combatChannel;
        [SerializeField] protected BattlefieldDataSO targetFieldData;
        
        [Header("Visual")]
        [SerializeField] private GameObject lineRendererPrefab;
        [SerializeField] private Vector3 lineOffset;
        [SerializeField] private Color outlineColor;
        
        [Header("Desc")]
        [SerializeField] private PoolItemSO descriptionItem;
        [SerializeField] private TextInfoSO descTextInfo;
        [SerializeField] private string description;
        [SerializeField] protected Transform descShowTrm;
        
        [Inject] protected PoolManagerMono _poolManager;
        [Inject] protected BattlefieldManager _battleFieldManager;
        [Inject] protected EnemyOutlineManager _enemyOutlineManager;

        public BattlefieldDataSO TargetFieldData => targetFieldData;
        public Color OutlineColor => outlineColor;
        
        private IReadOnlyList<Enemy> _currentFieldEnemies;
        private List<LineRenderer> _currentLineRenderers;
        private readonly HashSet<Enemy> _upgradedEnemies = new();
        private bool _isTargetBattleActive;
        
        protected override void AfterInitialize()
        {
            base.AfterInitialize();

            combatChannel.AddListener<StartBattlefieldEvent>(HandleStartBattleField);
            combatChannel.AddListener<CombatEndEvent>(HandleCombatEnd);
        }

        protected virtual void OnEnable()
        {
            _enemyOutlineManager?.Register(this);
            if (!_isTargetBattleActive || IsDead || _battleFieldManager == null ||
                _battleFieldManager.CurrentBattleFieldData != targetFieldData) return;

            SubscribeSpawnEvent();
            foreach (var enemy in _currentFieldEnemies)
                ApplyUpgradeToEnemy(enemy);
        }

        protected virtual void OnDisable()
        {
            UnsubscribeSpawnEvent();
            _enemyOutlineManager?.Unregister(this);
        }

        protected override void OnDestroy()
        {
            StopTrackingEnemies();
            _enemyOutlineManager?.Unregister(this);
            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleStartBattleField);
            combatChannel.RemoveListener<CombatEndEvent>(HandleCombatEnd);
            
            base.OnDestroy();
        }
        
        private void HandleStartBattleField(StartBattlefieldEvent evt)
        {
            StopTrackingEnemies();
            if (IsDead || !isActiveAndEnabled || targetFieldData != evt.currentFieldData) return;
            
            _currentFieldEnemies = evt.spawnEnemies;
            _isTargetBattleActive = true;
            SubscribeSpawnEvent();
            foreach (var enemy in _currentFieldEnemies)
                ApplyUpgradeToEnemy(enemy);
            ShowDescription(description);
            InitializeCreateConnectLine(_currentFieldEnemies.Count);
            OnApplyUpgradeEvent?.Invoke();
            
        }

        private void SubscribeSpawnEvent()
        {
            _battleFieldManager.OnSpawnEnemyEvent.RemoveListener(HandleSpawnEnemy);
            _battleFieldManager.OnSpawnEnemyEvent.AddListener(HandleSpawnEnemy);
        }

        private void UnsubscribeSpawnEvent()
        {
            if (_battleFieldManager != null)
                _battleFieldManager.OnSpawnEnemyEvent.RemoveListener(HandleSpawnEnemy);
        }

        private void HandleSpawnEnemy(Entity entity)
        {
            if (!_isTargetBattleActive || IsDead || !isActiveAndEnabled ||
                _battleFieldManager.CurrentBattleFieldData != targetFieldData) return;

            if (entity is Enemy enemy)
                ApplyUpgradeToEnemy(enemy);
        }

        private void ApplyUpgradeToEnemy(Enemy enemy)
        {
            if (enemy == null || enemy.IsDead || !_upgradedEnemies.Add(enemy)) return;

            enemy.OnDeadEvent.AddListener(HandleUpgradedEnemyDead);
            ApplyUpgrade(new[] { enemy });
        }

        private void HandleUpgradedEnemyDead(Entity entity)
        {
            entity.OnDeadEvent.RemoveListener(HandleUpgradedEnemyDead);
            // The same pooled instance must receive its upgrade again on its next spawn.
            if (entity is Enemy enemy)
                _upgradedEnemies.Remove(enemy);
        }

        private void HandleCombatEnd(CombatEndEvent evt)
        {
            StopTrackingEnemies();
        }

        private void StopTrackingEnemies()
        {
            _isTargetBattleActive = false;
            UnsubscribeSpawnEvent();
            foreach (var enemy in _upgradedEnemies)
            {
                if (enemy != null)
                    enemy.OnDeadEvent.RemoveListener(HandleUpgradedEnemyDead);
            }
            _upgradedEnemies.Clear();
        }
        
        protected virtual void ShowDescription(string desc)
        {
            if (descShowTrm == null || descriptionItem == null || descTextInfo == null) return;
            if(string.IsNullOrEmpty(desc)) return;
            
            var textObj = _poolManager.Pop<TextObject>(descriptionItem);
            textObj.ShowPopupText(desc, descTextInfo, descShowTrm.position, 1.5f);
        }
        
        private void InitializeCreateConnectLine(int enemyCount)
        {
            _currentLineRenderers = new List<LineRenderer>(enemyCount);
            
            for (int i = 0; i < enemyCount; i++)
            {
                _currentLineRenderers.Add(CreateConnectLine());
            }
        }

        private LineRenderer CreateConnectLine()
        {
            var obj = Instantiate(lineRendererPrefab, transform);
            LineRenderer item = obj.GetComponent<LineRenderer>();
                
            item.positionCount = 2;
            item.SetPosition(0, transform.position + lineOffset);
            item.endColor = outlineColor;
            item.startColor = outlineColor;

            return item;
        }
        
        protected override void HandleDeathEvent(IDamageContext _)
        {
            if(IsDead) return;
            StopTrackingEnemies();
            CancelUpgrade(_currentFieldEnemies);
            _enemyOutlineManager?.Unregister(this);
            
            base.HandleDeathEvent(_);
        }

        private void LateUpdate()
        {
            if (_battleFieldManager.CurrentBattleFieldData == null || targetFieldData != _battleFieldManager.CurrentBattleFieldData) return;
            
            if (_currentLineRenderers == null) return;

            UpdateLineRenderCount();
            
            for (int i = 0; i < _currentFieldEnemies.Count; i++)
            {
                Enemy enemy = _currentFieldEnemies[i];
                LineRenderer line = _currentLineRenderers[i];
                if (line != null && enemy && !enemy.IsDead)
                {
                     line.SetPosition(1, enemy.transform.position + lineOffset);
                }
            }
        }

        private void UpdateLineRenderCount()
        {
            int interval = _currentFieldEnemies.Count - _currentLineRenderers.Count;
            if (interval == 0) return;
            
            int count = Mathf.Abs(interval);
            if(interval < 0)
            {
                for (int i = 0; i < count; i++)
                {
                    Destroy(_currentLineRenderers[i]);
                }
                
                _currentLineRenderers.RemoveRange(0, count);
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    _currentLineRenderers.Add(CreateConnectLine());
                }
            }
        }
        
        protected abstract void ApplyUpgrade(IReadOnlyList<Enemy> targetEnemies);
        protected abstract void CancelUpgrade(IReadOnlyList<Enemy> targetEnemies);
    }
}
