using Code.Modules;

namespace Code.Skills.Core
{
    public interface IEquippable
    {
        public void Equip(ModuleOwner target);
        public void UnEquip(ModuleOwner target);
    }
}