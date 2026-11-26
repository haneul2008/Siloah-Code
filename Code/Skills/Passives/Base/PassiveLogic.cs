using System;
using Code.Modules;
using Code.Skills.Core;

namespace Code.Skills.Passives.Base
{
    public abstract class PassiveLogic : ISkillLogic, IEquippable, ISwitchable, ICloneable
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

        public void Equip(ModuleOwner target) => OnActivate(target);

        public void UnEquip(ModuleOwner target) => OnDeactivate(target);

        public virtual void Switch(bool isActive)
        {
            if (isActive)
                OnActivate(_owner);
            else
                OnDeactivate(_owner);
        }

        protected abstract void OnActivate(ModuleOwner target);

        protected abstract void OnDeactivate(ModuleOwner target);
        
        public object Clone() => MemberwiseClone();
    }
}
