using System;
using Code.Combat;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Contexts.Explosions;
using Code.Contexts.Summons;
using Code.Effects;
using Code.Entities;
using Code.Skills.Core;
using Code.Summons.Explosions;
using Code.Utility;
using Code.Utility.Properties.Shaders;
using DG.Tweening;
using UnityEngine;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;

namespace Code.Skills.ActiveSkills.FireSouls.FlameShieldSkills
{
    public class FlameShield : SkillSummon<FlameShieldSkillDataSO>, IDamageable
    {
        [Inject] private Injector _injector;

        [SerializeField] private PlayParticleVFX effect;

        private Entity _entity;
        private DamageModule _ownerDamageModule;
        private HealthModule _health;
        private ShaderPropertyModule _propertyModule;
        private Explosion _explosion;
        private Tween _maskingTween;
        private bool _isExpired;
        
        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);
            
            _entity = Owner as Entity;
            Debug.Assert(_entity != null, $"Owner is not entity {Owner}");
            
            _health = Owner.GetModule<HealthModule>();
            ActiveCanDamageable(false);

            _propertyModule = GetModule<ShaderPropertyModule>();
            _propertyModule.SetValue(_castedData.bottomMaskProperty, _castedData.bottomMaskInitValue);
            
            _ownerDamageModule = Owner.GetModule<DamageModule>();
            
            SetBottomMask(_castedData.bottomMaskTarget);
            
            effect.PlayVFX(transform.position, transform.rotation);
        }

        public void ExpireShield()
        {
            if(_isExpired) return;
            
            _isExpired = true;
            ActiveCanDamageable(true);
            SetBottomMask(_castedData.bottomMaskInitValue, Release);
        }

        public override void Release()
        {
            base.Release();
            
            _maskingTween?.Kill();
            Destroy(gameObject);
        }

        public bool TakeDamage(IDamageContext context)
        {
            int damage = CombatUtility.CalculateDamage(context, this);
            
            if(damage <= 0 || _isExpired) return false;
            
            ActiveCanDamageable(true);

            if (Owner is IKnockBackable knockBackable)
            {
                Vector3 attackPos = context.Attacker.AttackerTrm.position;
                float xDir = Mathf.Sign(transform.position.x - attackPos.x);
                knockBackable.KnockBack(_castedData.ownerKnockBackData, xDir, 1f);
            }

            Explode();
            Release();
            return true;
        }

        private void ActiveCanDamageable(bool canDamageable)
        {
            _health.CanDamageable = canDamageable;
            _entity.CanKnockback = canDamageable;
        }

        private void Explode()
        {
            GameObject instance = _injector.Instantiate(_castedData.explosionPrefab);
            Explosion explosion = instance.GetComponent<Explosion>();
            
            ExplosionContext explosionContext = new ExplosionContext(Owner, transform.position, Vector3.zero, _attackSource);
            
            explosion.SetUp(explosionContext);
        }
        
        private void SetBottomMask(float targetValue, Action onComplete = null)
        {
            _maskingTween = _propertyModule.SetValueTo(_castedData.bottomMaskProperty,
                    targetValue, _castedData.bottomMaskingDuration, onComplete).SetEase(Ease.OutCubic);
        }
    }
}
