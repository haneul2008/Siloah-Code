using System;
using Code.Enemies.Core;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "KillSelf", story: "kill [Self]", category: "Action", id: "85ad916a269ee0460105a9c3eb632e7c")]
public partial class KillSelfAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;

    protected override Status OnStart()
    {
        Self.Value.KillEnemy();
        return Status.Success;
    }
}

