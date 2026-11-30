using DependencyInjection.Runtime;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Effects;
using Code.Entities.Modules;
using Code.Modules;
using Code.Skills.Core;
using Code.Statuses;
using System.Collections.Generic;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Assets.Code.Skills.ActiveSkills.WaterSouls.WaterFloatSkills
{
    public class WaterFloatSkill : ActiveSkill<WaterFloatSkillDataSO>, IAttackable
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private Transform fireTrm;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private StatusPayLoad gravityShiftPayload;

        private EntityAnimatorTrigger _animTrigger;

        public Transform AttackerTrm => _entity.transform;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _animTrigger = owner.GetModule<EntityAnimatorTrigger>();
        }

        protected override void ExecuteSkill()
        {
            PoolingEffect effect = _poolManager.Pop<PoolingEffect>(_castedData.effectItem);
            effect.PlayVFX(fireTrm.position, transform.rotation);

            Fire();

            _animTrigger.OnAnimationEndTrigger += HandleAnimationEnd;
        }

        private void HandleAnimationEnd()
        {
            _animTrigger.OnAnimationEndTrigger -= HandleAnimationEnd;

            OnSkillEndEvent?.Invoke(this);
        }

        private void Fire()
        {
            DamageContext dmgContext = CalculateDamage(_castedData.attackData, this, out _);

            damageCaster.StartCasting();
            damageCaster.CastDamage(_castedData.casterData, dmgContext, out HashSet<IDamageable> hits);

            gravityShiftPayload.duration = _castedData.floatDuration;

            foreach(IDamageable damageable in hits)
            {
                if(damageable is IStatusHandler statusHandler)
                {
                    statusHandler.ApplyStatus(gravityShiftPayload);
                }
            }
        }
    }
}