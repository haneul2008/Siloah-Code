using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "IncreaseBlackboardValue", story: "Increase [blackboardValue] by [amount] to [maximumValue]", category: "Action", id: "0fb7cb56bcc145ab0fe8019d2cfe3f46")]
public partial class IncreaseBlackboardValueAction : Action
{
    [SerializeReference] public BlackboardVariable<int> blackboardValue;
    [SerializeReference] public BlackboardVariable<int> Amount;
    [SerializeReference] public BlackboardVariable<int> MaximumValue;

    protected override Status OnStart()
    {
        blackboardValue.Value = (blackboardValue.Value + Amount.Value) % (MaximumValue.Value + 1);
        return Status.Success;
    }
}

