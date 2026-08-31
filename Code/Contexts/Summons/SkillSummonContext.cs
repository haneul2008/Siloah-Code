using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Skills;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Contexts.Summons
{
    public class SkillSummonContext : SummonContext
    {
        public IAttackSource AttackSource { get; private set; }
        public SkillDataSO SkillData { get; private set; }
        public DamageContext DamageContext { get; private set; }
        
        public SkillSummonContext(ModuleOwner owner, Vector3 position, Vector3 rotation, IAttackSource attackSource, SkillDataSO skillData, DamageContext dmgContext) : base(owner, position, rotation)
        {
            AttackSource = attackSource;
            SkillData = skillData;
            DamageContext = dmgContext;
        }
    }
}