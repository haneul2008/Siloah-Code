using Code.Modules;
using Code.Skills.Core;

namespace Code.Skills.Passives.Base
{
    public abstract class PassiveLogic : ISkillLogic, IEquippable
    {
        protected PassiveDataSO _passiveData;
        protected ModuleOwner _owner;
        
        public virtual void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            _owner = owner;
            _passiveData = skillData as PassiveDataSO;
        }

        public virtual void UpdateSkill()
        {
        }

        public abstract void Equip(ModuleOwner target);

        public abstract void UnEquip(ModuleOwner target);
    }
}