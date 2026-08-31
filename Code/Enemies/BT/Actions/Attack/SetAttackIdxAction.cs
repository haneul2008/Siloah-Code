using Code.Enemies.Core.Attack;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetAttackIdx", story: "set [Attacker] index to [NewValue]", category: "Action", id: "86b00c1b0511eebe7199b6f99f93d56e")]
public partial class SetAttackIdxAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyAttackController> Attacker;
    [SerializeReference] public BlackboardVariable<int> NewValue;

    protected override Status OnStart()
    {
        Attacker.Value.SelectAttackData(NewValue.Value);
        return Status.Success;
    }
}

