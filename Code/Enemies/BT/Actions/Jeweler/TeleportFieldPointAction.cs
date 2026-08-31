using Code.Enemies.Core;
using System;
using Code.Enemies.Core.BossSystem.Bosses;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "TeleportFieldPoint", story: "teleport to field [Left] or [Right] for [Self] by [Point]", category: "Action", id: "72565add0aad3012ff5610c7199ad0a2")]
public partial class TeleportFieldPointAction : Action
{
    [SerializeReference] public BlackboardVariable<Transform> Left;
    [SerializeReference] public BlackboardVariable<Transform> Right;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<JewelerBoss.JewelerPoint> Point;

    private float Offset = 2f;
    
    protected override Status OnStart()
    {
        Point.Value = Random.value > 0.5f ? JewelerBoss.JewelerPoint.LeftField : JewelerBoss.JewelerPoint.RightField;
        Self.Value.transform.position = Point.Value == JewelerBoss.JewelerPoint.LeftField ? Left.Value.position : Right.Value.position;
        Self.Value.transform.position += Vector3.forward * Random.Range(-Offset, Offset);
        
        return Status.Success;
    }
}