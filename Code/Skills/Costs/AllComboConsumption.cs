using System;
using Code.Combat;
using Code.Modules;
using Code.Skills.Core;

namespace Code.Skills.Costs
{
    [Serializable]
    public class AllComboConsumption : ISkillAction
    {
        public void Execute(ModuleOwner owner, SkillDataSO skillData)
        {
            ComboManager.Instance.ResetComboCount(ComboResetType.Consume);
        }
    }
}