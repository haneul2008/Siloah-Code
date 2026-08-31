using System.Collections.Generic;
using Code.Battlefield;
using Code.Combat;
using Code.Effects;
using Code.Enemies.Core;
using Code.UI.TextObjects;
using EventSystem;
using GondrLib.Dependencies;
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
        [SerializeField] private Transform descShowTrm;

        [Inject] protected PoolManagerMono _poolManager;
        [Inject] protected BattlefieldManager battleFieldManager;
        [Inject] protected EnemyOutlineManager enemyOutlineManager;

        public BattlefieldDataSO TargetFieldData => targetFieldData;
        public Color OutlineColor => outlineColor;
        
        private IReadOnlyList<Enemy> _currentFieldEnemies;
        private List<LineRenderer> _currentLineRenderers;
        private int _prevEnemyCount;
        
        protected override void AfterInitialize()
        {
            base.AfterInitialize();

            combatChannel.AddListener<StartBattlefieldEvent>(HandleStartBattleField);
        }

        protected virtual void OnEnable()
        {
            enemyOutlineManager?.Register(this);
        }

        protected virtual void OnDisable()
        {
            enemyOutlineManager?.Unregister(this);
        }

        protected override void OnDestroy()
        {
            enemyOutlineManager?.Unregister(this);
            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleStartBattleField);
            
            base.OnDestroy();
        }

        private void HandleStartBattleField(StartBattlefieldEvent evt)
        {
            if (targetFieldData != evt.currentFieldData) return;
            
            _currentFieldEnemies = evt.spawnEnemies;
            ApplyUpgrade(_currentFieldEnemies);
            ShowDescription(description);
            InitializeCreateConnectLine(_currentFieldEnemies.Count);
            OnApplyUpgradeEvent?.Invoke();
            
        }
        
        protected virtual void ShowDescription(string desc)
        {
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

        protected override void HandleDeathEvent()
        {
            if(IsDead) return;
            CancelUpgrade(_currentFieldEnemies);
            enemyOutlineManager?.Unregister(this);
            
            base.HandleDeathEvent();
        }

        private void LateUpdate()
        {
            if (battleFieldManager.CurrentBattleFieldData == null || targetFieldData != battleFieldManager.CurrentBattleFieldData) return;
            
            if (_currentLineRenderers == null || _currentLineRenderers.Count == 0) return;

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
