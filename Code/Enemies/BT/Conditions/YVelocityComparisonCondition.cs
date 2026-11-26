using Code.Entities.Modules;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "YVelocityComparison", story: "[Movement] YVelocity [operator] [value]", category: "Conditions", id: "078009b250f79cb3277bcf9c8dd406d6")]
public partial class YVelocityComparisonCondition : Condition
{
    [SerializeReference] public BlackboardVariable<EntityMovement> Movement;
    [Comparison(comparisonType: ComparisonType.All)]
    [SerializeReference] public BlackboardVariable<ConditionOperator> Operator;
    [SerializeReference] public BlackboardVariable<float> Value;

    public override bool IsTrue()
    {
        if(Movement == null || Movement.Value == null) return false;

        return ConditionUtils.Evaluate(Movement.Value.VerticalVelocity, Operator, Value.Value);
    }

    public override void OnStart()
    {
    }

    public override void OnEnd()
    {
    }
}
