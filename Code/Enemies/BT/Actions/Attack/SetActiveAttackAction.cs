using Code.Enemies.Core.Attack;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetActiveAttack", story: "set [Attack] by [ControlType]", category: "Action", id: "d8b33843e5136e0696c44956c1ca8883")]
public partial class SetActiveAttackAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyAttackController> Attack;
    [SerializeReference] public BlackboardVariable<AttackerControlType> ControlType;

    protected override Status OnStart()
    {
        switch(ControlType.Value)
        {
            case AttackerControlType.Start:
                Attack.Value.StartAttack();
                break;
            case AttackerControlType.AttackImmediately:
                Attack.Value.HandleAttackTrigger();
                break;
            case AttackerControlType.End:
                Attack.Value.EndAttack();
                break;
            default:
                Debug.LogWarning($"Cant control attacker");
                break;
        }
        
        return Status.Success;
    }
}

