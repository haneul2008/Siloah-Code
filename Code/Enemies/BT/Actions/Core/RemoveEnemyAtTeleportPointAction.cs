using Code.Enemies.Core.NormalEnemies;
using System;
using Code.Enemies.Core;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RemoveEnemyAtTeleportPoint", story: "remove [self] from teleport point", category: "Action", id: "3d823ee4d9867032c525b155587fb6ea")]
public partial class RemoveEnemyAtTeleportPointAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;

    protected override Status OnStart()
    {
        Self.Value.BattleManager.RemoveEnemyAtActiveTeleport(Self);
        return Status.Success;
    }
}

