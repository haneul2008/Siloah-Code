using System;
using Code.Enemies.Core;
using Code.Entities.Modules;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(
    name: "AirborneWakeUp",
    story: "wait for [Trigger] end and safely finish airborne recovery",
    category: "Action",
    id: "9c5e7c6a4f3b4d2e8a1f0b7c6d5e4f30")]
public partial class AirborneWakeUpAction : Action
{
    private const float MaxWaitDuration = 3f;

    [SerializeReference] public BlackboardVariable<EntityAnimatorTrigger> Trigger;

    private EntityAnimatorTrigger _trigger;
    private Enemy _enemy;
    private EntityMovement _movement;
    private bool _isTriggered;
    private float _startTime;

    protected override Status OnStart()
    {
        _isTriggered = false;
        _startTime = Time.time;
        _trigger = Trigger?.Value;

        if (_trigger == null)
        {
            Debug.LogError($"[{nameof(AirborneWakeUpAction)}] Animator trigger is missing.");
            return Status.Success;
        }

        _enemy = _trigger.GetComponentInParent<Enemy>();
        _movement = _enemy?.GetModule<EntityMovement>();

        if (_enemy == null || _movement == null)
        {
            Debug.LogError($"[{nameof(AirborneWakeUpAction)}] Enemy or movement module is missing.");
            return Status.Success;
        }

        // These calls are idempotent with the preceding graph nodes. Keeping them here
        // makes this action the owner of the temporary recovery state and its cleanup.
        _enemy.SetGhostLayer(true);
        _movement.SetUseGravity(false);

        _trigger.OnAnimationEndTrigger += HandleAnimationEnd;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_isTriggered)
            return Status.Success;

        if (Time.time - _startTime < MaxWaitDuration)
            return Status.Running;

        Debug.LogWarning($"[{nameof(AirborneWakeUpAction)}] AnimationEnd timed out for {_enemy?.name}.");
        return Status.Success;
    }

    protected override void OnEnd()
    {
        if (_trigger != null)
            _trigger.OnAnimationEndTrigger -= HandleAnimationEnd;

        if (_enemy == null || _movement == null)
            return;

        // Always release the temporary wake-up state, including when another behavior
        // interrupts this action. A newly-started airborne knockback still owns its Wall
        // exclusion, so do not restore that collision while it is active.
        _enemy.SetGhostLayer(false);
        _movement.SetUseGravity(true);

        if (_movement.IsAirborneKnockbackActive == false)
            _movement.SetWallCollision(true);
    }

    private void HandleAnimationEnd() => _isTriggered = true;
}
