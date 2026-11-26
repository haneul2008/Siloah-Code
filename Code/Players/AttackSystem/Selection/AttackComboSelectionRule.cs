using System;
using Code.Players.AttackSystem.Data;
using Code.Players.AttackSystem.Selection.Conditions;
using UnityEngine;

namespace Code.Players.AttackSystem.Selection
{
    [Serializable]
    public class AttackComboSelectionRule
    {
        public string description;
        public AttackComboGroupSO group;

        [Tooltip("모든 조건을 만족해야 선택한다. 빈 배열은 항상 만족하는 기본 규칙이며, 누락된 조건 참조는 불일치로 처리한다.")]
        public AttackComboConditionSO[] conditions;

        public bool Matches(in AttackComboContext context)
        {
            if (group == null || conditions == null) return false;

            foreach (var condition in conditions)
                if (condition == null || !condition.Matches(context)) return false;

            return true;
        }
    }
}
