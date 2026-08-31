using Code.Enemies.Core;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SpawnSelf", story: "spawn [Self]", category: "Action", id: "310286a9d041991493a927c0df123e6c")]
public partial class SpawnSelfAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;

    protected override Status OnStart()
    {
        Self.Value.EnemySpawner.Spawn();
        return Status.Success;
    }
}

