using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetTargetPosition", story: "Set [targetPosition] from [targetObject]", category: "Action", id: "33a038e198b1f4c1e258bcfd3c927936")]
public partial class SetTargetPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;
    [SerializeReference] public BlackboardVariable<GameObject> TargetObject;

    protected override Status OnStart()
    {
        TargetPosition.Value = TargetObject.Value.transform.position;

        return Status.Success;
    }
}

