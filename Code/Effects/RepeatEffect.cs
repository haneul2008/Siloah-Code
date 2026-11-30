using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.InputSystem;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;
using Random = UnityEngine.Random;

namespace Code.Effects
{
    //나중에 리팩토링
    public class RepeatEffect : PlayParticleVFX
    {
        [Inject] private PoolManagerMono _poolManager;

        public event Action OnEffectPlay;
        
        [SerializeField] private List<PoolItemSO> effects;
        [SerializeField] private List<Transform> positions;
        [SerializeField] private float delay;
        [SerializeField] private int cnt;
        [SerializeField] private bool isTestMode;
        
        private readonly HashSet<PoolingEffect> _effectSet = new HashSet<PoolingEffect>();

        public override async void PlayVFX(Vector3 position, Quaternion rotation)
        {
            _effectSet.Clear();
            
            if(isOnPosition == false)
                transform.position = position;
            if(lockRotation == false)
                transform.rotation = rotation;
            
            int effectIdx = Random.Range(0, effects.Count);
            int positionIdx = -1;
            for (int i = 0; i < cnt; i++)
            {
                positionIdx = Mathf.Clamp(positionIdx + 1, 0,  positions.Count - 1);
                
                PoolingEffect effect = _poolManager.Pop<PoolingEffect>(effects[effectIdx]);
                effect.PlayVFX(positions[positionIdx].position, rotation);
                
                effectIdx = (effectIdx + 1) % effects.Count;
                
                OnEffectPlay?.Invoke();
                
                _effectSet.Add(effect);
                
                await Awaitable.WaitForSecondsAsync(delay);
            }
        }

        public override void StopVFX()
        {
            foreach (PoolingEffect effect in _effectSet)
            {
                effect.StopPoolEffect();
            }
            
            _effectSet.Clear();
        }

        private void Update()
        {
#if UNITY_EDITOR
            if(Keyboard.current.slashKey.wasPressedThisFrame && isTestMode)
                PlayVFX(transform.position, transform.rotation);
#endif
        }
    }
}