using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Effects;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Skills.Core;
using Code.Souls.Core;
using Code.Statuses;
using DependencyInjection.Runtime.Extensions;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class FirePassive : StatPassiveLogic, IAttackable
    {
        [Inject] private PoolManagerMono _poolManager;
        [Inject] private Injector _injector;

        public Transform AttackerTrm => _owner.transform;
        
        [SerializeField] private GameObject damageCasterPrefab;
        [SerializeField] private DetectorDataSO damageCasterData;
        [SerializeField] private StatSO damageStat;
        [SerializeField] private AttackDataSO attackData;
        [SerializeField] private StatusPayLoad ignitePayload;
        [SerializeField] private PoolItemSO hitEffect;
        
        private IAttackSource _ownerSource;
        private DamageModule _damageModule;
        private DamageCaster _targetCaster;
        private Transform _casterPivot;
        private bool _isSpreadAttack;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);
            
            _ownerSource = owner as IAttackSource;
            
            Debug.Assert(_ownerSource != null, $"Owner is not attack source : {owner}");
            
            _casterPivot = new GameObject("Fire spread caster pivot").transform;
            _casterPivot.SetParent(owner.transform, false);
            
            _damageModule = owner.GetModule<DamageModule>();

            GameObject instance = _injector.Instantiate(damageCasterPrefab, _casterPivot);
            _targetCaster = instance.GetComponent<DamageCaster>();
        }

        protected override void OnActivate(ModuleOwner target)
        {
            base.OnActivate(target);

            _damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
        }

        protected override void OnDeactivate(ModuleOwner target)
        {
            base.OnDeactivate(target);
            
            _damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
        }

        private void HandleBeforeDamageCalculate(DamageContext context)
        {
            _isSpreadAttack = context.Attacker == this;
            
            context.DamageModifiers.Add(HandleDamageModify);
        }

        private float HandleDamageModify(IDamageable damageable)
        {
            ApplyIgnite(damageable);
            
            if (_isSpreadAttack || CastSpreadAttack(damageable, out HashSet<IDamageable> hits) == false) return 0.0f;

            PlayEffect(hits);
            
            return 0.0f;
        }

        private void ApplyIgnite(IDamageable damageable)
        {
            if(damageable is IStatusHandler statusHandler == false) return;
            
            statusHandler.ApplyStatus(ignitePayload);
        }

        private bool CastSpreadAttack(IDamageable target, out HashSet<IDamageable> hits)
        {
            hits = null;
            
            if (target is MonoBehaviour mono == false) return false;
            
            DamageContext dmgContext = _damageModule.GetDamageContext(damageStat, attackData, _ownerSource, this, out _
            , false, 0f, SoulType.NONE, _passiveData.signatureColor);
            
            _casterPivot.transform.position = mono.transform.position;
            _targetCaster.StartCasting();
            _targetCaster.Mark(mono.transform);
            return _targetCaster.CastDamage(damageCasterData, dmgContext, out hits);
        }

        private void PlayEffect(HashSet<IDamageable> hits)
        {
            foreach (IDamageable damageable in hits)
            {
                if(damageable is MonoBehaviour mono == false) continue;
                
                PoolingEffect effect = _poolManager.Pop<PoolingEffect>(hitEffect);
                effect.PlayVFX(mono.transform.position, Quaternion.identity);
            }
        }
    }
}
