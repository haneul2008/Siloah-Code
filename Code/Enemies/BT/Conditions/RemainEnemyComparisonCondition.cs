using Code.Enemies.Core.BossSystem;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "RemainEnemyComparison", story: "[Self] Remain enemy [operator] to [value]", category: "Conditions", id: "c206ebc4a5cb152b1d0ce5e20d9a2946")]
public partial class RemainEnemyComparisonCondition : Condition
{
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<Boss> Self;
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<int> Value;

    public override bool IsTrue()
    {
        if (Self == null || Self.Value == null || Operator == null || Value == null) return false;

        var enemies = Self.Value.CurrentBattleFieldEnemies;
        return enemies != null && ConditionUtils.Evaluate(enemies.Count, Operator, Value.Value);
    }
}
