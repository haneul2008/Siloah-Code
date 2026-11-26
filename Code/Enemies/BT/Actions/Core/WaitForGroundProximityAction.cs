using System;
using Code.Detectors.Datas;
using Code.Enemies.Core;
using Code.Entities.Modules;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Wait For Ground Proximity", story: "Wait for [Movement] to approach [GroundData] using [LeadTime] seconds within [MaximumDistance] metres from [RayOriginHeight] height", category: "Action/Enemy", id: "85f8f2fe90a74c0f935ae73999122410")]
public partial class WaitForGroundProximityAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityMovement> Movement;
    [SerializeReference] public BlackboardVariable<DetectorDataSO> GroundData;
    [SerializeReference] public BlackboardVariable<float> LeadTime = new BlackboardVariable<float>(0.15f);
    [SerializeReference] public BlackboardVariable<float> MaximumDistance = new BlackboardVariable<float>(3f);
    [SerializeReference] public BlackboardVariable<float> RayOriginHeight = new BlackboardVariable<float>(0.3f);

    private EntityMovement _movement;
    private Enemy _enemy;

    protected override Status OnStart()
    {
        _movement = Movement?.Value;
        _enemy = _movement?.Entity as Enemy;
        if (_movement == null || _enemy == null || GroundData?.Value == null
            || GroundData.Value.detectLayerMask.value == 0 || LeadTime == null || MaximumDistance == null
            || RayOriginHeight == null || !IsFinitePositive(LeadTime.Value)
            || !IsFinitePositive(MaximumDistance.Value) || !IsFinitePositive(RayOriginHeight.Value))
        {
            LogFailure("Movement, its Enemy owner, ground detection data, and positive finite proximity settings are required.");
            return Status.Failure;
        }

        return EvaluateProximity();
    }

    protected override Status OnUpdate() => EvaluateProximity();

    private Status EvaluateProximity()
    {
        if (_movement == null || _enemy == null || !_enemy.isActiveAndEnabled || _enemy.IsDead
            || _movement.IsAirborneKnockbackActive)
            return Status.Failure;

        // A fast physics step may have crossed the lead window. Continue to the original landing branch;
        // the BeforeLanding cue node then skips its late sound instead of blocking the attack.
        if (_movement.IsGrounded)
            return Status.Success;

        float fallSpeed = -_movement.VerticalVelocity;
        if (!_movement.UseGravity || fallSpeed <= 0f)
            return Status.Running;

        Vector3 origin = _enemy.transform.position + Vector3.up * RayOriginHeight.Value;
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit,
                MaximumDistance.Value + RayOriginHeight.Value, GroundData.Value.detectLayerMask,
                QueryTriggerInteraction.Ignore))
            return Status.Running;

        float groundDistance = Mathf.Max(0f, hit.distance - RayOriginHeight.Value);
        float predictedDistance = fallSpeed * Mathf.Max(LeadTime.Value, Time.fixedDeltaTime);
        return groundDistance <= predictedDistance ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
        // The BT owns cancellation and restart; no Update loop, coroutine, or listener survives this node.
        _movement = null;
        _enemy = null;
    }

    private static bool IsFinitePositive(float value)
        => !float.IsNaN(value) && !float.IsInfinity(value) && value > 0f;
}
