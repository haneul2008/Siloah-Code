using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Skills.ActiveSkills.UltimateSkills.ComboSlashSkills;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Contexts.Summons
{
    public class ComboSlashContext : SkillSummonContext
    {
        public ComboSlashStep ComboSlashStep { get; private set; }
        
        public ComboSlashContext(ModuleOwner owner, Vector3 position, Vector3 rotation, IAttackSource attackSource, SkillDataSO skillData, DamageContext dmgContext, ComboSlashStep comboSlashStep) : base(owner, position, rotation, attackSource, skillData, dmgContext)
        {
            ComboSlashStep = comboSlashStep;
        }
    }
}