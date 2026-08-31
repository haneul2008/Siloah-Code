using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Explosions;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Effects;
using Code.Skills.Core;
using Code.Statuses;
using Code.Summons.Base;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

namespace Code.Summons.Explosions
{
    public class Explosion<T> : Summon<T>, IAttackable where T : ExplosionContext
    {
        [SerializeField] protected DamageCaster damageCaster;
        [SerializeField] protected PlayParticleVFX particle;
        [SerializeField] protected float duration;
        
        public Transform AttackerTrm => transform;

        protected ExplosionDataSO _data;
        protected IAttackSource _attackSource;
        private Tween _releaseTween;
        
        protected DamageContext _damageContext;
        protected bool _canStackCombo;

        public override void SetUp(T context)
        {
            base.SetUp(context);

            Init(context);
            Explode();
            _releaseTween = DOVirtual.DelayedCall(duration, Release);
        }

        protected virtual void Init(T context)
        {
            _damageContext = context.DamageContext;
            _canStackCombo = context.CanStackCombo;
            _data = context.Data;
            _attackSource = context.AttackSource;
        }

        protected virtual void Explode()
        {
            particle.PlayVFX(transform.position, Quaternion.identity);
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(_data.damageCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            if(hits.Count > 0)
                ComboManager.Instance.AddCombo();
            
            foreach (IDamageable hit in hits)
            {
                if (hit is IStatusHandler statusHandler == false) continue;

                foreach (StatusPayLoad payLoad in _data.statusPayLoads)
                {
                    statusHandler.ApplyStatus(payLoad);
                }
            }
            
            if(hits.Count > 0 && _canStackCombo)
                ComboManager.Instance.AddCombo();
        }

        public override void Release()
        {
            base.Release();
            
            _releaseTween?.Kill();
        }
    }
}