using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Code.UI.Visual
{
    public abstract class BaseEffect<T, TEffect> : MonoBehaviour, IEffect where T : Component where TEffect : BaseEffectData
    {
        [SerializeField] protected TEffect[] effectDatas;

        protected readonly Dictionary<string, TEffect> _effects = new Dictionary<string, TEffect>();

        protected T target;

        // private bool _isCurrentStateApplied;
        private int _stateRevision;
        private CancellationTokenSource _applyCancellationSource = new CancellationTokenSource();
        private CancellationTokenSource _disableCancellationSource = new CancellationTokenSource();
        protected bool _isInitialized = false;

        // public List<TEffect> GetStyles()
        // {
        //     var res = new List<TEffect>();
        //     res.Add(defaultStyle);
        //     res.AddRange(styleDatas);
        //     return res;
        // }

        // private struct MultiStateEntry
        // {
        //     public string Key;
        //     public string[] States;
        // }

        protected virtual async  void Start()
        {
            try
            {
                await UniTask.WaitForEndOfFrame();
                _isInitialized = true;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        public virtual void Initialize(GameObject tar)
        {
            target = tar.GetComponent<T>();
            _stateRevision++;
            ResetApplyCancellation();

            if (effectDatas == null)
                return;

            for (var i = 0; i < effectDatas.Length; i++)
            {
                var effectData = effectDatas[i];
                if (effectData == null || string.IsNullOrEmpty(effectData.State)) continue;
                if (_effects.ContainsKey(effectData.State)) continue;

                _effects.Add(effectData.State, effectData);
            }
        }

        public async UniTask PlayEffect(string effect, int priority = 0)
        {
            if (string.IsNullOrEmpty(effect)) return;
            
            if (!_effects.ContainsKey(effect))
                return;

            _stateRevision++;
            ResetApplyCancellation();
            await ApplyEffectSafely(_effects[effect], _stateRevision);
        }

        protected CancellationToken ApplyCancellationToken => _applyCancellationSource.Token;
        protected CancellationToken DisableCancellationToken => EnsureDisableCancellationSource().Token;

        private void ResetApplyCancellation()
        {
            _applyCancellationSource.Cancel();
            _applyCancellationSource.Dispose();
            _applyCancellationSource = new CancellationTokenSource();
        }

        private CancellationTokenSource EnsureDisableCancellationSource()
        {
            if (_disableCancellationSource == null || _disableCancellationSource.IsCancellationRequested)
            {
                _disableCancellationSource?.Dispose();
                _disableCancellationSource = new CancellationTokenSource();
            }

            return _disableCancellationSource;
        }

        protected virtual void OnDisable()
        {
            if (_disableCancellationSource == null) return;
            _disableCancellationSource.Cancel();
        }

        protected virtual void OnDestroy()
        {
            _applyCancellationSource.Cancel();
            _disableCancellationSource.Cancel();
            _applyCancellationSource.Dispose();
            _disableCancellationSource.Dispose();
        }

        private async UniTask ApplyEffectSafely(TEffect effect, int revision)
        {
            if (effect == null || target == null) return;
            if (revision != _stateRevision) return;

            try
            {
                await ApplyEffect(effect);
                /*if (revision == _stateRevision)
                    _isCurrentStateApplied = true;*/
            }
            catch (OperationCanceledException)
            {
                // A newer state invalidated this apply.
            }
        }

        protected abstract UniTask ApplyEffect(TEffect effect);
    }

    [Serializable]
    public abstract class BaseEffectData
    {
        // [Tooltip("Name of the State. If multiple states are applied, the one with the highest priority will take effect." +
        //          "If you want to apply style when multiple states are active, name it by joining state names with <b>'&'</b>, e.g. 'state1&state2'")]
        public string State = "default";
        public Ease Ease = Ease.OutQuint;
        public float Duration = 0.125f;
    }
}