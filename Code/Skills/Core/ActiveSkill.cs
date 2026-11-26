using Code.Modules;
using UnityEngine;

namespace Code.Skills.Core
{
    public abstract class ActiveSkill<T> : Skill, ISwitchable where T : ActiveSkillDataSO
    {
        protected T _castedData;

        public virtual void Switch(bool isActive)
        {
        }

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _castedData = SkillData as T;
            Debug.Assert(_castedData != null, $"Casted data is null : {SkillData}");
        }
    }
}
