using Code.Players.AttackSystem.Data;
using UnityEngine;

namespace Code.Players.AttackSystem.Selection.Conditions.Impl
{
    [CreateAssetMenu(fileName = "ActiveComboGroupCondition", menuName = "SO/Combat/Combo Conditions/Active Group")]
    public class ActiveComboGroupConditionSO : AttackComboConditionSO
    {
        public AttackComboGroupSO group;
        [Tooltip("켜면 지정한 그룹의 hitCombo 진행 중에만 만족한다.")]
        public bool requireHitCombo = true;

        public override bool Matches(in AttackComboContext context) =>
            group != null && context.IsChainActive && context.CurrentGroup == group &&
            group.Contains(context.CurrentCombo) &&
            (!requireHitCombo || context.CurrentCombo == group.hitCombo);
    }
}
