using Code.Combat;
using Code.Entities;
using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetCanDamage", story: "[Self] Set [health] can damage to [value]", category: "Action", id: "a5a94e4d9d2a1d06da7ae29c41d36b56")]
public partial class SetCanDamageAction : Action
{
    [SerializeReference] public BlackboardVariable<Entity> Self;
    [SerializeReference] public BlackboardVariable<HealthModule> Health;
    [SerializeReference] public BlackboardVariable<bool> Value;

    protected override Status OnStart()
    {
        Health.Value.CanDamageable = Value.Value;
        Self.Value.CanKnockback = Value.Value;

        return Status.Success;
    }
}

