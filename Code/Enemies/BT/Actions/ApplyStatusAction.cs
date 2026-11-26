using Code.Entities;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Code.Statuses;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ApplyStatus", story: "Apply [statusType] to [target]", category: "Action", id: "14ab7af766d82e373d1cc3a21cb2f321")]
public partial class ApplyStatusAction : Action
{
    [SerializeReference] public BlackboardVariable<StatusType> StatusType;
    [SerializeReference] public BlackboardVariable<Entity> Target;
    [SerializeReference] public BlackboardVariable<float> Duration;
    [SerializeReference] public BlackboardVariable<float> Value;

    protected override Status OnStart()
    {
        StatusPayLoad payLoad = new StatusPayLoad(StatusType.Value, Duration.Value, Value.Value);
        if(Target.Value != null && Target.Value is IStatusHandler statusHandler)
            statusHandler.ApplyStatus(payLoad);

        return Status.Success;
    }
}

