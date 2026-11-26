using Code.Enemies.Core.BossSystem.Bosses;
using Code.Entities.Modules;
using Code.Extensions;
using System;
using System.Drawing;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RushToTargetPosition", story: "[Movement] Rush to [targetPosition]", category: "Action", id: "74a9c6c8170a0a2c846d3c2c4e4523d1")]
public partial class RushToTargetPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityMovement> Movement;
    [SerializeReference] public BlackboardVariable<Vector3> TargetPosition;
    [SerializeReference] public BlackboardVariable<float> StopDistance;

    protected override Status OnStart()
    {
        Vector3 dir = TargetPosition.Value - Movement.Value.Entity.transform.position;
        Movement.Value.SetMoveDirection(dir.normalized);

        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Vector3 selfPos = Movement.Value.Entity.transform.position.RemoveY();
        Vector3 targetPos = TargetPosition.Value.RemoveY();
        float distance = Vector3.Distance(selfPos, targetPos);

        return distance <= StopDistance.Value ? Status.Success : Status.Running; 
    }

    protected override void OnEnd()
    {
        Movement.Value.StopMovement();
    }
}

