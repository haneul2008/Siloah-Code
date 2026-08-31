using System;
using Code.Enemies.Core;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[MovedFrom(true, null, "Assembly-CSharp", "TeleportRandomPatrolPointAction")]
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RandomTeleport", story: "[self] teleport to the random teleport point.", category: "Action", id: "3c25be580ee74021187220217b513080")]
public partial class RandomTeleportAction : Action
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;

    protected override Status OnStart()
    {
        Vector3 patrolPoint = Self.Value.BattleManager.GetRandomTeleportPoint(Self);
        Transform currentTrn = Self.Value.transform;
        
        currentTrn.position = new Vector3(patrolPoint.x, currentTrn.position.y, patrolPoint.z);
        
        return Status.Success;
    }
}

