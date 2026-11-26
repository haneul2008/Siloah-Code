using Code.Entities.Modules;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToYPosition", story: "move [Movement] to Y [TargetY], immediately [IsImmediate], from ground [FromGround]", category: "Action", id: "cbcd831e036723ab3446a8458b5e6fd4")]
public partial class MoveToYPositionAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityMovement> Movement;
    [SerializeReference] public BlackboardVariable<float> TargetY;
    [SerializeReference] public BlackboardVariable<bool> IsImmediate;
    [SerializeReference] public BlackboardVariable<bool> FromGround = new BlackboardVariable<bool>();
    
    private float _destinationY;

    protected override Status OnStart()
    {
        float baseY = Movement.Value.Entity.transform.position.y;
        if (FromGround != null && FromGround.Value)
        {
            if (!Movement.Value.TryGetGroundY(out baseY))
                return Status.Failure;
        }

        _destinationY = baseY + TargetY.Value;
        
        if (IsImmediate.Value)
        {
            Vector3 position = Movement.Value.Entity.transform.position;
            position.y = _destinationY;

            Movement.Value.WarpTo(position);
            return Status.Success;
        }
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (Movement.Value.MoveToPosY(_destinationY))
            return Status.Success;

        return Status.Running;
    }
}

