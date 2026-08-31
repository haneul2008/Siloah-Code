using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Projectiles;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using Code.Statuses;
using Code.Summons.Projectiles;
using Code.Utility;
using UnityEngine;
using UnityEngine.Events;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.ActiveSkills.FireSouls.FlamePunchSkills
{
    public class FlamePunchSkill : Skill<FlamePunchSkillDataSO>, IAttackable
    {
        public UnityEvent OnAttackSuccessEvent;
        
        public Transform AttackerTrm => transform;
        
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private PlayParticleVFX punchTrailEffect;
        [SerializeField] private Transform fireTrm;
        
        private EntityMovement _movement;
        private EntityAnimatorTrigger _animTrigger;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);
            
            _movement = owner.GetModule<EntityMovement>();
            _animTrigger = owner.GetModule<EntityAnimatorTrigger>();
        }

        protected override void ExecuteSkill()
        {
            _movement.CanManualMove = false;

            _animTrigger.OnAttackTrigger += HandleAttack;
            _animTrigger.OnAnimationEndTrigger += HandleAnimationEnd;

            Vector3 effectPos = punchTrailEffect.transform.position;
            effectPos.z = transform.position.z + 0.01f;
            punchTrailEffect?.PlayVFX(effectPos, transform.rotation);
        }

        private void HandleAttack()
        {
            DamageContext dmgContext = CalculateDamage(_castedData.paunchAttackData, this, out _);
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(_castedData.paunchCasterData, dmgContext, out HashSet<IDamageable> hits);

            if(hits.Count == 0) return;

            foreach (IDamageable hit in hits)
            {
                if(hit is IStatusHandler statusHandler)
                    statusHandler.ApplyStatus(_castedData.ignitePayLoad);
            }
            
            ComboManager.Instance.AddCombo();

            Vector3 force = _castedData.paunchAttackData.successAttackForce;
            force.x *= EntityUtility.GetFacingDirection(_entity).x;
            
            _movement.StopMovement();
            _movement.AddForce(force);
            
            PlayHitEffect(fireTrm.position);
            SpawnProjectile(fireTrm.position);
            
            OnAttackSuccessEvent?.Invoke();
        }

        private void PlayHitEffect(Vector3 targetPos)
        {
            PoolingEffect effect = PoolManagerMono.Instance.Pop<PoolingEffect>(_castedData.hitEffectItem);
            effect.PlayVFX(targetPos, Quaternion.identity);
        }

        private void SpawnProjectile(Vector3 targetPos)
        {
            DefaultProjectile projectile = PoolManagerMono.Instance.Pop<DefaultProjectile>(_castedData.projectileItem);

            Vector3 dir = EntityUtility.GetFacingDirection(_entity);

            ProjectileDataSO projectileData = _castedData.projectileData;
            
            DamageContext dmgContext = _damageModule.GetDamageContext(_castedData.majorDamageStat, projectileData.attackData
                , this, projectile, out _, true, dir.x);
            
            ProjectileContext context = new ProjectileContext(_entity, targetPos, transform.eulerAngles,
                _castedData.projectileData, this, dmgContext, true, dir);
            
            projectile.SetUp(context);
        }

        private void HandleAnimationEnd()
        {
            UnSubscribeAnimTrigger();

            OnSkillEndEvent?.Invoke(this);
        }

        private void UnSubscribeAnimTrigger()
        {
            _animTrigger.OnAttackTrigger -= HandleAttack;
            _animTrigger.OnAnimationEndTrigger -= HandleAnimationEnd;
            
            _movement.CanManualMove = true;
        }

        public override void EndImmediately()
        {
            base.EndImmediately();
            
            UnSubscribeAnimTrigger();
            
            punchTrailEffect.StopVFX();
        }
    }
}