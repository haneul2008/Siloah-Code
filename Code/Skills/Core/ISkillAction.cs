using Code.Modules;

namespace Code.Skills.Core
{
    public interface ISkillAction
    {
        public void Execute(ModuleOwner owner, SkillDataSO skillData);
    }
}