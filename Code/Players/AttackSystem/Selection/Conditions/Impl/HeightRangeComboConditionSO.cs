using UnityEngine;

namespace Code.Players.AttackSystem.Selection.Conditions.Impl
{
    [CreateAssetMenu(fileName = "HeightRangeComboCondition", menuName = "SO/Combat/Combo Conditions/Height Range")]
    public class HeightRangeComboConditionSO : AttackComboConditionSO
    {
        public bool useMinimum = true;
        [Tooltip("최소 높이 이상일 때 만족한다.")]
        public float minimumHeight;
        public bool useMaximum;
        [Tooltip("최대 높이 미만일 때 만족한다. 인접한 높이 구간의 경계가 겹치지 않도록 한다.")]
        public float maximumHeight;

        public override bool Matches(in AttackComboContext context) =>
            !float.IsNaN(context.Height) &&
            (!useMinimum || context.Height >= minimumHeight) &&
            (!useMaximum || context.Height < maximumHeight);
    }
}
