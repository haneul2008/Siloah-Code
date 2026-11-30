using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Explosions;
using Code.Detectors;
using Code.Effects;
using Code.Statuses;
using Code.Summons.Base;
using DG.Tweening;
using UnityEngine;

namespace Code.Summons.Explosions
{
    public class Explosion : Summon<ExplosionContext>, IAttackable
    {
        [Inject] private ComboManager _comboManager;

        [SerializeField] protected DamageCaster damageCaster;
        [SerializeField] protected PlayParticleVFX particle;
        [SerializeField] protected ExplosionDataSO explosionData;
        [SerializeField] protected float duration;
        
        public Transform AttackerTrm => transform;
        
        protected IAttackSource _attackSource;
        private Tween _releaseTween;
        
        protected DamageContext _damageContext;

        public override void SetUp(ExplosionContext context)
        {
            base.SetUp(context);

            Init(context);
            Explode();
            _releaseTween = DOVirtual.DelayedCall(duration, Release);
        }

        protected virtual void Init(ExplosionContext context)
        {
            _attackSource = context.AttackSource;
            
            DamageModule damageModule = context.Owner.GetModule<DamageModule>();
            _damageContext = damageModule.GetDamageContext(explosionData.majorStat, explosionData.attackData,
                _attackSource, this, out _, color: explosionData.signatureColor);
        }

        protected virtual void Explode()
        {
            particle.PlayVFX(transform.position, Quaternion.identity);
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(explosionData.damageCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            foreach (IDamageable hit in hits)
            {
                if (hit is IStatusHandler statusHandler == false) continue;

                foreach (StatusPayLoad payLoad in explosionData.statusPayLoads)
                {
                    statusHandler.ApplyStatus(payLoad);
                }
            }
            
            if(hits.Count > 0 && explosionData.canStackCombo)
                _comboManager.AddCombo();
            
            AfterExplosion(hits);
        }

        protected virtual void AfterExplosion(HashSet<IDamageable> hits)
        {
        }

        public override void Release()
        {
            base.Release();
            
            _releaseTween?.Kill();
        }
    }
}
