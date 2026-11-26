using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Code.Enemies.Core;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetHitImmune", story: "Set [Enemy] hit immune to [value]", category: "Action", id: "a27a5dc1b6ab0c6f525667b4e1aab5fd")]
public partial class SetHitImmuneAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Enemy;
    [SerializeReference] public BlackboardVariable<bool> Value;

    protected override Status OnStart()
    {
        if(Enemy.Value.TryGetComponent(out Enemy enemy))
            enemy.SetHitImmune(Value.Value);

        return Status.Success;
    }
}

