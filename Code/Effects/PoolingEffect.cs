using System;
using System.Collections.Generic;
using System.Linq;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Effects
{
    public class PoolingEffect : MonoBehaviour, IPoolable
    {
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;

        [SerializeField] private List<GameObject> effectObjects;
        [SerializeField] private bool useDuration;
        [SerializeField] private float duration;
        [SerializeField] private bool followParent; //자식 playable위치, 회전 동기화가 필요할때(이펙트들 포지션, 회전 lock 해주기)

        private Pool _myPool;
        private bool _isStopping;
        private int _useVersion;

        private HashSet<IPlayableVFX> _playableVFXs;

        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
            _playableVFXs = effectObjects.Select(effect =>
            {
                IPlayableVFX playableVFX = effect.GetComponent<IPlayableVFX>();
                Debug.Assert(playableVFX != null, $"effect object must have IPlayableVFX component");
                return playableVFX;
            }).ToHashSet();
        }

        public void ResetItem()
        {
            _isStopping = false;
            _useVersion++;
            foreach (IPlayableVFX playableVFX in _playableVFXs)
                playableVFX.StopVFX();
        }

        public async void PlayVFX(
            Vector3 position,
            Quaternion rotation,
            Transform parent = null,
            bool useUnscaledTime = false)
        {
            SetParent(parent);
            
            if (followParent)
            {
                transform.position = position;
                transform.rotation = rotation;
            }

            foreach (IPlayableVFX playableVFX in _playableVFXs)
            {
                if (playableVFX is PlayParticleVFX particleVFX)
                    particleVFX.SetUseUnscaledTime(useUnscaledTime);

                playableVFX.PlayVFX(position, rotation);
            }

            if (useDuration)
            {
                int version = _useVersion;
                try
                {
                    if (useUnscaledTime)
                        await WaitForSecondsRealtime(duration);
                    else
                        await Awaitable.WaitForSecondsAsync(duration, destroyCancellationToken);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                
                if (version == _useVersion)
                    StopPoolEffect();
            }
        }

        private async Awaitable WaitForSecondsRealtime(float seconds)
        {
            float endTime = Time.unscaledTime + Mathf.Max(0f, seconds);
            while (Time.unscaledTime < endTime)
                await Awaitable.NextFrameAsync(destroyCancellationToken);
        }

        public void SetDuration(float duration)
        {
            this.duration = duration;
        }
        
        public void SetParent(Transform parent) => transform.SetParent(parent);

        public async void StopPoolEffect()
        {
            if (this == null || _isStopping) return;
            _isStopping = true;
            int version = _useVersion;

            foreach (IPlayableVFX playableVFX in _playableVFXs)
                playableVFX.StopVFX();

            try
            {
                await Awaitable.WaitForSecondsAsync(2f, destroyCancellationToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }

            if (version == _useVersion)
                _myPool.Push(this);
        }

        [ContextMenu("GetEffect")]
        public void GetChildEffects()
        {
            effectObjects = GetComponentsInChildren<PlayParticleVFX>().Select(vfx => vfx.gameObject).ToList();
        }
        
        private void OnValidate()
        {
            if (effectObjects == null) return;

            foreach (GameObject effect in effectObjects.ToList())
            {
                IPlayableVFX playableVFX = effect.GetComponent<IPlayableVFX>();
                if (playableVFX == null)
                {
                    effectObjects.Remove(effect);
                    Debug.LogError($"effect object must have IPlayableVFX component");
                }
            }
        }
    }
}
