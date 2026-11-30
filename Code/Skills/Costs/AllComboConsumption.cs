using DependencyInjection.Runtime;
using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;

namespace Code.Skills.Costs
{
    [Serializable]
    public class AllComboConsumption : ISkillAction, ICloneable
    {
        [Inject] private ComboManager _comboManager;

        public object Clone() => MemberwiseClone();

        public void Execute(ModuleOwner owner, SkillDataSO skillData)
        {
            _comboManager.ResetComboCount(ComboResetType.Consume);
        }
    }
}
