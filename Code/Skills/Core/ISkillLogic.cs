using Code.Modules;
using Code.Souls.Core;

namespace Code.Skills.Core
{
    public interface ISkillLogic
    {
        public void InitializeSkill(ModuleOwner owner, SkillDataSO skillData);
        public void UpdateSkill();
    }
}