using Code.Enemies.Core;
using System;
using Code.Enemies.Core.BossSystem.Bosses;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TeleportPlatformPoint", story: "teleport to platform [Left] or [Right] for [Self] by [Point]", category: "Action", id: "5c267654de5bcc83a60157a235300a00")]
public partial class TeleportRandomPointAction : Action
{
    [SerializeReference] public BlackboardVariable<Transform> Left;
    [SerializeReference] public BlackboardVariable<Transform> Right;
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<JewelerBoss.JewelerPoint> Point;
    
    protected override Status OnStart()
    {
        Self.Value.StatusCompo.ClearStatus();
        Self.Value.transform.position = Random.value > 0.5f ? Left.Value.position : Right.Value.position;
        Point.Value = JewelerBoss.JewelerPoint.Platform;
        return Status.Success;
    }
}

