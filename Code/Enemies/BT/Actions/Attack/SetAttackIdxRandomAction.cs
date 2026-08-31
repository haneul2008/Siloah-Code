using Code.Enemies.Core.Attack;
using System;
using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetAttackIdxRandom", story: "set [Attacker] index to [NewValue]", category: "Action", id: "063064f8fac7879304c3626a4b709e79")]
public partial class SetAttackIdxRandomAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyAttackController> Attacker;
    [SerializeReference] public BlackboardVariable<List<int>> NewValue;

    protected override Status OnStart()
    {
        Attacker.Value.SelectAttackData(NewValue.Value[Random.Range(0, NewValue.Value.Count)]);
        return Status.Success;
    }
}

