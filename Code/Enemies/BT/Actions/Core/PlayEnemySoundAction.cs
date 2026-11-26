using System;
using Code.Enemies.Core;
using Code.Enemies.Core.EnemyModules;
using Code.Entities.Modules;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

[BlackboardEnum]
public enum EnemyLandingSoundCue
{
    BeforeLanding,
    Landing
}

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Play Enemy Landing Sound", story: "Play [Cue] sound from [Movement] enemy sound data", category: "Action/Enemy", id: "16207258dbdd481ebd14c68bb1ea614c")]
public partial class PlayEnemySoundAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityMovement> Movement;
    [SerializeReference] public BlackboardVariable<EnemyLandingSoundCue> Cue;

    protected override Status OnStart()
    {
        EntityMovement movement = Movement?.Value;
        Enemy enemy = movement?.Entity as Enemy;
        EnemySoundController soundController = enemy?.GetModule<EnemySoundController>();
        if (movement == null || enemy == null || soundController == null || Cue == null)
        {
            LogFailure("Movement, its Enemy owner, EnemySoundController, and a landing cue are required.");
            return Status.Failure;
        }

        if (!enemy.isActiveAndEnabled || enemy.IsDead || movement.IsAirborneKnockbackActive)
            return Status.Failure;

        switch (Cue.Value)
        {
            case EnemyLandingSoundCue.BeforeLanding:
                // Never play a 'before landing' cue after contact if one physics step skipped its window.
                if (!movement.IsGrounded)
                    soundController.PlayBeforeLandingSound();
                return Status.Success;
            case EnemyLandingSoundCue.Landing:
                if (!movement.IsGrounded)
                {
                    LogFailure("Landing cue must follow a successful ground-contact wait.");
                    return Status.Failure;
                }
                soundController.PlayLandingSound();
                return Status.Success;
            default:
                LogFailure("Unsupported enemy landing cue.");
                return Status.Failure;
        }
    }
}
