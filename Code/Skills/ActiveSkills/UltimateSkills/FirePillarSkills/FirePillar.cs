using DependencyInjection.Runtime;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Skills.Core;
using Code.Statuses;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Skills.ActiveSkills.UltimateSkills.FirePillarSkills
{
    public class FirePillar : SkillSummon<FirePillarSkillDataSO>, IPoolable, IAttackable
    {
        [Inject] private ComboManager _comboManager;

        public UnityEvent OnExplosionEvent;
        
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        public Transform AttackerTrm => transform;

        [SerializeField] private PlayParticleVFX effect;
        [SerializeField] private DamageCaster damageCaster;

        private Tween _explosionTween;
        private Pool _myPool;

        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);

            _explosionTween = DOVirtual.DelayedCall(_castedData.explosionDelay, Explosion);
        }

        private void Explosion()
        {
            effect?.PlayVFX(transform.position, Quaternion.identity);
            damageCaster.StartCasting();
            damageCaster.CastDamage(_castedData.damageCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            if(hits.Count > 0)
                _comboManager.AddCombo();
            
            foreach (IDamageable hit in hits)
            {
                if(hit is IStatusHandler statusHandler)
                    statusHandler.ApplyStatus(_castedData.ignitePayLoad);
            }
            
            OnExplosionEvent?.Invoke();
        }

        public void SetUpPool(Pool pool) => _myPool = pool;

        public void ResetItem()
        {
            
        }
        
        public override void Release()
        {
            base.Release();
            
            _explosionTween?.Kill();
            _myPool.Push(this);
        }
    }
}