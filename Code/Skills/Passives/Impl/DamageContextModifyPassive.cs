using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Skills.Passives.Base;
using Code.Skills.Passives.ContextModifiers;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class DamageContextModifyPassive : PassiveLogic
    {
        [SerializeField, Tooltip("list가 비어있다면 모든 공격에 대해 적용")] protected List<AttackDataSO> targetAttacks;
        [SerializeReference, SubclassSelector] protected IContextModify<DamageContext> modifier;

        protected override void OnActivate(ModuleOwner target)
        {
            DamageModule damageModule = target.GetModule<DamageModule>();
            Debug.Assert(damageModule != null, $"not found damage damageModule: {target}");
            damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
        }

        protected override void OnDeactivate(ModuleOwner target)
        {
            DamageModule damageModule = target.GetModule<DamageModule>();
            Debug.Assert(damageModule != null, $"not found damage damageModule: {target}");
            damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
        }

        protected virtual void HandleBeforeDamageCalculate(DamageContext context)
        {
            if (IsEmptyTargetAttacks() || targetAttacks.Contains(context.AttackData))
                modifier.Modify(context);
        }

        public virtual void AddTargetAttack(AttackDataSO attackData)
        {
            if (targetAttacks is null)
                targetAttacks = new List<AttackDataSO>();

            if (targetAttacks.Contains(attackData)) return;

            targetAttacks.Add(attackData);
        }

        public virtual void RemoveTargetAttack(AttackDataSO attackData)
        {
            if (targetAttacks is null) return;

            targetAttacks.Remove(attackData);
        }

        protected bool IsEmptyTargetAttacks() => targetAttacks is null || targetAttacks.Count == 0;
    }
}
