using Code.Modules;

namespace Code.Skills.Core
{
    public interface ISkillCondition
    {
        public bool CanExecute(ModuleOwner owner, SkillDataSO skillData, out SkillUseFailType failType);
    }
}