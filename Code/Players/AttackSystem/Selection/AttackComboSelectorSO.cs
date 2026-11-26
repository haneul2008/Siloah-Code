using System;
using Code.Players.AttackSystem.Data;
using UnityEngine;

namespace Code.Players.AttackSystem.Selection
{
    [CreateAssetMenu(fileName = "AttackComboSelector", menuName = "SO/Combat/AttackComboSelector")]
    public class AttackComboSelectorSO : ScriptableObject
    {
        [Tooltip("위에서부터 검사하여 처음 만족하는 규칙의 그룹을 선택한다. 기본 규칙은 마지막에 둔다.")]
        public AttackComboSelectionRule[] rules = Array.Empty<AttackComboSelectionRule>();

        public AttackComboGroupSO Resolve(in AttackComboContext context)
        {
            if (rules == null) return null;

            foreach (var rule in rules)
                if (rule != null && rule.Matches(context)) return rule.group;

            return null;
        }
    }
}
