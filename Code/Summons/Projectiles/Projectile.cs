using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Projectiles;
using Code.Detectors;
using Code.Extensions;
using Code.Skills.Core;
using Code.Statuses;
using Code.Summons.Base;
using DG.Tweening;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Summons.Projectiles
{
    public abstract class Projectile<T> : PoolingSummon<T>, IAttackable where T : ProjectileContext
    {
        public Transform AttackerTrm => transform;

        [SerializeField] protected DamageCaster damageCaster;

        protected ProjectileDataSO _data;
        protected Rigidbody _rigid;
        protected IAttackSource _attackSource;
        protected Vector3 _dir;
        protected DamageContext _damageContext;
        protected Tween _releaseTween;

        protected override void Awake()
        {
            base.Awake();

            _rigid = GetComponent<Rigidbody>();
        }

        private void OnDestroy()
        {
            _releaseTween?.Kill();
        }

        public override void SetUp(T context)
        {
            base.SetUp(context);

            _data = context.Data;
            _attackSource = context.AttackSource;
            _dir = context.Dir;
            _damageContext = context.DamageContext;

            damageCaster?.StartCasting();

            _releaseTween = DOVirtual.DelayedCall(_data.lifeTime, Release);
        }

        protected virtual void FixedUpdate()
        {
            _rigid.linearVelocity = _dir * _data.speed;
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            CastDamage(other.gameObject);
        }

        protected virtual void CastDamage(GameObject target)
        {
            if (target.IsSameLayer(_data.targetLayer) == false || damageCaster == null) return;

            damageCaster.CastDamage(_data.damageCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            foreach (IDamageable hit in hits)
            {
                if (hit is IStatusHandler statusHandler == false) continue;

                foreach (StatusPayLoad payLoad in _data.statusPayLoads)
                {
                    statusHandler.ApplyStatus(payLoad);
                }
            }
        }
    }
}