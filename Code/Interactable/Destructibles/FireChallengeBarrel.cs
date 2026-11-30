using System;
using System.Collections.Generic;
using Code.Contexts.Combats;
using Code.Enemies.Core;
using Code.Entities.Modules;
using Code.Statuses;
using DG.Tweening;
using EventSystem;
using Feedbacks;
using UnityEngine;
using UnityEngine.Events;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Code.Interactable.Destructibles
{
    [Serializable]
    public struct FireChallengeEnergyStepData
    {
        public float targetEnergyStep; // 0~1 퍼센트
        public float size;
        public Color color;
    }

    public class FireChallengeBarrel : EnemyUpgradeTotem
    {
        [Inject] private Injector _injector;

        [SerializeField] private UnityEvent OnEnergyAddEvent;
        [SerializeField] private GameEventChannelSO statusChannel;
        [SerializeField] GameObject energyDropFeedbackPlayerPrefab;
        [SerializeField] private GameObject spawnSoulItem;
        
        [SerializeField] List<FireChallengeEnergyStepData> energyStepList;
        [SerializeField] private int maxEnergy = 100;
        [SerializeField] private float lerpDuration = 0.25f;
        [SerializeField] private float incrementSize = 0.08f;

        private EntityRenderer _renderer;
        
        private Dictionary<Enemy, (UnityAction<int>, GameObject)> _enemyFeedbacks;
        
        private int _currentEnergy = 0;
        private int _currentEnergyStepIndex = -1;
        
        private float _curretSize;
        private Color _curretColor;
        private Sequence _visualSequence;
        private Vector3 _initialScale;
        private bool _hasInitialScale;
        
        public override void Initialize()
        {
            StopVisualSequence();
            _currentEnergy = 0;
            _currentEnergyStepIndex = -1;

            _enemyFeedbacks = new Dictionary<Enemy, (UnityAction<int>, GameObject)>();

            base.Initialize();

            _renderer = GetModule<EntityRenderer>();
            Debug.Assert(_renderer != null, $"{nameof(_renderer)} is not found in {gameObject.name}");

            // Capture once so reinitialization never compounds an animated scale.
            if (!_hasInitialScale && _renderer != null && _renderer.Visual != null)
            {
                _initialScale = _renderer.Visual.transform.localScale;
                _hasInitialScale = true;
            }

            // Leave the authored appearance still until the first threshold is reached.
            UpdateStep();

            spawnSoulItem.SetActive(false);
        }
        
        public void AddEnergy(int amount)
        {
            _currentEnergy += amount;
            
            var evt = StatusEvents.FireChallengeGaugeEvent.Initializer(_currentEnergy, maxEnergy, this, descShowTrm, 0, _curretSize);
            statusChannel.RaiseEvent(evt);
            OnEnergyAddEvent?.Invoke();
            
            if (_currentEnergy >= maxEnergy)
            {
                _healthModule.OnDeadEvent?.Invoke(null);
                return;
            }

            UpdateStep();
        }
        
        protected override void HandleDeathEvent(IDamageContext _)
        {
            if (IsDead) return;
            
            var evt = StatusEvents.FireChallengeGaugeHideEvent.Initializer(this);
            statusChannel.RaiseEvent(evt);
            
            spawnSoulItem.SetActive(true);
            spawnSoulItem.transform.SetParent(null);
            
            StopVisualSequence();
            base.HandleDeathEvent(_);
        }

        [ContextMenu("Test/Add Energy (+10)")]
        private void TestAddEnergy()
        {
            if (!CanTestAddEnergy()) return;

            AddEnergy(10);
            Debug.Log($"{name}: Energy {_currentEnergy}/{maxEnergy}, IsDead {IsDead}", this);
        }

        [ContextMenu("Test/Add Energy (+10)", true)]
        private bool CanTestAddEnergy()
        {
            return Application.isPlaying && isActiveAndEnabled && !IsDead && _healthModule != null;
        }
        
        private void OnValidate()
        {
            if (energyDropFeedbackPlayerPrefab != null)
            {
                if (!energyDropFeedbackPlayerPrefab.TryGetComponent<FeedbackPlayer>(out var _))
                {
                    energyDropFeedbackPlayerPrefab = null;
                }
            }

            if (energyStepList != null)
            {
                for (int i = 0; i < energyStepList.Count; i++)
                {
                    var stepData = energyStepList[i];
                    stepData.targetEnergyStep = Mathf.Clamp01(stepData.targetEnergyStep);
                    stepData.size = Mathf.Max(0.01f, stepData.size);
                    energyStepList[i] = stepData;
                }
            }
        }
        
        private void UpdateStep()
        {
            int nextStepIndex = -1;
            if (energyStepList != null)
            {
                float currentPercent = Mathf.Clamp01(((float)_currentEnergy) / maxEnergy);
                
                for (int i = 0; i < energyStepList.Count; i++)
                {
                    if (currentPercent < energyStepList[i].targetEnergyStep) break;
                    nextStepIndex = i;
                }
            }

            if (nextStepIndex == _currentEnergyStepIndex) return;
            _currentEnergyStepIndex = nextStepIndex;
            if (_currentEnergyStepIndex < 0)
            {
                StopVisualSequence();
                return;
            }

            var stepData = energyStepList[_currentEnergyStepIndex];
            SetBarrel(stepData.size, stepData.color);
            UpdateVisuals();
        }
        
        private void UpdateVisuals()
        {
            // Keep the currently displayed values when changing energy steps.
            StopVisualSequence();
            if (_currentEnergyStepIndex < 0 || !isActiveAndEnabled || _renderer == null || _renderer.Visual == null) return;
            
            var visual = _renderer.Visual;
            float duration = Mathf.Max(0.01f, lerpDuration);
            float targetSize = Mathf.Max(0.01f, _curretSize);
            float contractedSize = Mathf.Max(0.01f, targetSize + Mathf.Max(0f, incrementSize));
            Vector3 targetScale = _initialScale * targetSize;
            Vector3 contractedScale = _initialScale * contractedSize;
            Color targetColor = _curretColor;
            Color flashColor = Color.Lerp(targetColor, Color.white, 0.25f);
            flashColor.a = targetColor.a;
            
            _visualSequence = DOTween.Sequence();
            _visualSequence.Append(visual.transform.DOScale(targetScale, duration).SetEase(Ease.InOutSine));
            _visualSequence.Join(visual.DOColor(targetColor, duration).SetEase(Ease.InOutSine));
            _visualSequence.OnComplete(() =>
            {
                // Only loop the pulse: replaying the transition would snap to its old starting values.
                _visualSequence = DOTween.Sequence();
                _visualSequence.Append(visual.transform.DOScale(contractedScale, duration).SetEase(Ease.InOutSine));
                _visualSequence.Join(visual.DOColor(flashColor, duration).SetEase(Ease.InOutSine));
                _visualSequence.Append(visual.transform.DOScale(targetScale, duration * 0.5f).SetEase(Ease.OutQuad));
                _visualSequence.Join(visual.DOColor(targetColor, duration * 0.5f).SetEase(Ease.OutQuad));
                _visualSequence.SetLoops(-1, LoopType.Restart);
                _visualSequence.Play();
            });
            _visualSequence.Play();
        }

        private void StopVisualSequence()
        {
            _visualSequence?.Kill(false);
            _visualSequence = null;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (_renderer != null && _currentEnergyStepIndex >= 0 && _visualSequence == null)
                UpdateVisuals();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            StopVisualSequence();
        }

        protected override void OnDestroy()
        {
            StopVisualSequence();
            ClearEnergyFeedbacks();
            base.OnDestroy();
        }
        
        private void SetBarrel(float size, Color color)
        {
            _curretSize = size;
            _curretColor = color;
        }

        protected override void ApplyUpgrade(IReadOnlyList<Enemy> targetEnemies)
        {
            if (targetEnemies == null || targetEnemies.Count <= 0) return;

            foreach (var enemy in targetEnemies)
            {
                // A pooled enemy may still have the callback from its previous life.
                if (_enemyFeedbacks.TryGetValue(enemy, out var previousFeedback))
                {
                    enemy.OnHitEvent.RemoveListener(previousFeedback.Item1);
                    Destroy(previousFeedback.Item2);
                }

                //여기서 프리팹 소환해서 자식으로 넣고 구독 시키기 and cancel에서 지우기
                var feedbackObj = _injector.Instantiate(energyDropFeedbackPlayerPrefab, enemy.transform);
                var feedbackPlayer = feedbackObj.GetComponent<FeedbackPlayer>();
                
                UnityAction<int> hitAction = (_) => feedbackPlayer.PlayFeedbacks();
                _enemyFeedbacks[enemy] = (hitAction, feedbackObj);
                
                enemy.OnHitEvent.AddListener(hitAction);
            }
        }
        
        protected override void CancelUpgrade(IReadOnlyList<Enemy> targetEnemies)
        {
            ClearEnergyFeedbacks();
            if (targetEnemies == null) return;
            
            _battleFieldManager.KillAllBattleEnemies(true);
        }

        private void ClearEnergyFeedbacks()
        {
            if (_enemyFeedbacks == null) return;

            foreach (var entry in _enemyFeedbacks)
            {
                if (entry.Key != null)
                    entry.Key.OnHitEvent.RemoveListener(entry.Value.Item1);
                if (entry.Value.Item2 != null)
                    Destroy(entry.Value.Item2);
            }
            _enemyFeedbacks.Clear();
        }
    }
}
