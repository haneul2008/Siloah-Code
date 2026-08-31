using Code.Enemies.Core.BossSystem.Bosses;
using Code.Enemies.Core.EnemyModules;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "RushAttackByJewel", story: "rush to [Movement] [LeftPoint] or [RightPoint] by [Point]", category: "Action", id: "5f9b8b0239de3f4cf6ac96c4c8d93b92")]
public partial class RushAttackByJewelAction : Action
{
    [SerializeReference] public BlackboardVariable<EnemyMovement> Movement;
    [SerializeReference] public BlackboardVariable<Transform> LeftPoint;
    [SerializeReference] public BlackboardVariable<Transform> RightPoint;
    [SerializeReference] public BlackboardVariable<JewelerBoss.JewelerPoint> Point;

    private float _targetXPos;
    
    private float Offset = 2f;
    
    protected override Status OnStart()
    {
        // 현재 위치의 반대 위치를 타겟 위치로 정함
        Vector3 targetPos = Point.Value == JewelerBoss.JewelerPoint.RightField ? LeftPoint.Value.transform.position : RightPoint.Value.transform.position;
        targetPos = new Vector3(targetPos.x, targetPos.y, targetPos.z + Random.Range(-Offset, Offset));
        Vector3 dir = targetPos - Movement.Value.Entity.transform.position;
        Movement.Value.SetMoveDirection(dir.normalized);
        _targetXPos = targetPos.x;
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        float distance = Mathf.Abs(Movement.Value.Entity.transform.position.x - _targetXPos);
        
        if (distance <= 0.2f)
        {
            Point.Value = Point.Value == JewelerBoss.JewelerPoint.RightField ? JewelerBoss.JewelerPoint.LeftField : JewelerBoss.JewelerPoint.RightField;
            return Status.Success;
        }
        
        return Status.Running;
    }
}

