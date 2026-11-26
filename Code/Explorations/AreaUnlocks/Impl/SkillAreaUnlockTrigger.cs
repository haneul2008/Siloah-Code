using System.Collections.Generic;
using System.Linq;
using Code.Combat;
using Code.Contexts;
using Code.Contexts.Combats;
using Code.Skills;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Explorations.AreaUnlocks.Impl
{
    public class SkillAreaUnlockTrigger : DamageableAreaUnlockTrigger
    {
        [SerializeField] private List<ActiveSkillDataSO> targetSkills;

        private HashSet<ActiveSkillDataSO> _targetSkillSet;

        protected override void Awake()
        {
            base.Awake();

            _targetSkillSet = targetSkills.ToHashSet();
        }

        protected override void HandleDead(IDamageContext _)
        {
            base.HandleDead(_);
            
            RequestUnlock();
            Destroy(gameObject);
        }

        public override bool TakeDamage(IDamageContext context)
        {
            if (context.Source is Skill skill && _targetSkillSet.Contains(skill.SkillData))
            {
                return _health.TakeDamage(context);
            }

            return false;
        }
    }
}
