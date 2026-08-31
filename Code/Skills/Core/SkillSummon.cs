using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Entities.StatSystem;
using Code.Modules;
using Code.Summons;
using Code.Summons.Base;
using UnityEngine;

namespace Code.Skills.Core
{
    public abstract class SkillSummon<TContext, TData> : Summon<TContext> where TContext : SkillSummonContext where TData : ActiveSkillDataSO
    {
        protected IAttackSource _attackSource;
        protected TData _castedData;
        protected DamageContext _damageContext;

        public override void SetUp(TContext context)
        {
            base.SetUp(context);
            
            _attackSource = context.AttackSource;
            _castedData = context.SkillData as TData;
            Debug.Assert(_castedData != null, $"casted data is null : {context.SkillData}");
            _damageContext = context.DamageContext;
        }
    }
    
    public abstract class SkillSummon<TData> : SkillSummon<SkillSummonContext, TData> where TData : ActiveSkillDataSO
    {}
}