using Code.Enemies.Core.Attack;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ThrowJewel", story: "throw jewel [MinCnt] to [MaxCnt] by [Attacker]", category: "Action", id: "7f9119f63c59cb9e036ce1ba148ffb62")]
public partial class ThrowJewelAction : Action
{
    [SerializeReference] public BlackboardVariable<int> MinCnt;
    [SerializeReference] public BlackboardVariable<int> MaxCnt;
    [SerializeReference] public BlackboardVariable<EnemyAttackController> Attacker;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}

