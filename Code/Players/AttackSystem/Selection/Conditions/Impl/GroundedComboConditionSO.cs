using UnityEngine;

namespace Code.Players.AttackSystem.Selection.Conditions.Impl
{
    [CreateAssetMenu(fileName = "GroundedComboCondition", menuName = "SO/Combat/Combo Conditions/Grounded")]
    public class GroundedComboConditionSO : AttackComboConditionSO
    {
        [Tooltip("켜면 지상, 끄면 공중일 때 만족한다.")]
        public bool requireGrounded = true;

        public override bool Matches(in AttackComboContext context) => context.IsGrounded == requireGrounded;
    }
}
