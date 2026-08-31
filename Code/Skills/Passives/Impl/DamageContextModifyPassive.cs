using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Skills.Core;
using Code.Skills.Passives.Base;
using Code.Skills.Passives.ContextModifiers;
using UnityEngine;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class DamageContextModifyPassive : EnhanceablePassiveLogic
    {
        [SerializeField, Tooltip("list가 비어있다면 모든 공격에 대해 적용")] protected List<AttackDataSO> targetAttacks;
        [SerializeReference, SubclassSelector] protected IContextModify<DamageContext> modifier;

        protected float _prevModifier;
        
        public override void Equip(ModuleOwner target)
        {
            DamageModule damageModule = target.GetModule<DamageModule>();
            Debug.Assert(damageModule != null, $"not found damage damageModule: {target}");
            damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
        }
        
        public override void UnEquip(ModuleOwner target)
        {
            DamageModule damageModule = target.GetModule<DamageModule>();
            Debug.Assert(damageModule != null, $"not found damage damageModule: {target}");
            damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
        }

        protected virtual void HandleBeforeDamageCalculate(DamageContext context)
        {
            if (targetAttacks is null || targetAttacks.Count == 0 || targetAttacks.Contains(context.AttackData))
            {
                modifier.Modify(context);
            }
        }

        public override void Enhance(float enhancementMultiplier)
        {
            if(modifier is IEnhanceable enhanceable) enhanceable.Enhance(enhancementMultiplier);
        }

        public override void Rollback()
        {
            if(modifier is IEnhanceable enhanceable) enhanceable.Rollback();
        }
    }
}