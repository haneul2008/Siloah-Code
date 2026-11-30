using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Projectiles;
using Code.Detectors;
using Code.Extensions;
using Code.Modules;
using Code.Statuses;
using Code.Summons.Base;
using DG.Tweening;
using UnityEngine;

namespace Code.Summons.Projectiles
{
    public class Projectile : PoolingSummon<ProjectileContext>, IAttackable
    {
        [Inject] private ComboManager _comboManager;

        public Transform AttackerTrm => transform;

        [SerializeField] protected DamageCaster damageCaster;
        [SerializeField] protected ProjectileDataSO projectileData;

        protected ModuleOwner _owner;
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

        public override void SetUp(ProjectileContext context)
        {
            base.SetUp(context);

            _owner = context.Owner;
            _attackSource = context.AttackSource;
            _dir = context.Dir;
            
            DamageModule damageModule = context.Owner.GetModule<DamageModule>();
            _damageContext = damageModule.GetDamageContext(projectileData.majorStat, projectileData.attackData,
                _attackSource, this, out _, color: projectileData.signatureColor);

            damageCaster?.StartCasting();

            _releaseTween = DOVirtual.DelayedCall(projectileData.lifeTime, Release);
        }

        protected virtual void FixedUpdate()
        {
            _rigid.linearVelocity = _dir * projectileData.speed;
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            CastDamage(other.gameObject);
        }

        protected virtual void CastDamage(GameObject target)
        {
            if (target.IsSameLayer(projectileData.targetLayer) == false || damageCaster == null) return;

            damageCaster.CastDamage(projectileData.damageCasterData, _damageContext, out HashSet<IDamageable> hits);
            
            foreach (IDamageable hit in hits)
            {
                if (hit is IStatusHandler statusHandler == false) continue;

                foreach (StatusPayLoad payLoad in projectileData.statusPayLoads)
                {
                    statusHandler.ApplyStatus(payLoad);
                }
            }
            
            if(hits.Count > 0 && projectileData.canStackCombo)
                _comboManager.AddCombo();
        }

        public override void Release()
        {
            base.Release();
            
            _releaseTween?.Kill();
        }
    }
}
