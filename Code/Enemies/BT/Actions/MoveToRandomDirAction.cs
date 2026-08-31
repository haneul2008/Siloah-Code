using Code.Entities;
using System;
using Code.Enemies.Core;
using Code.Entities.Modules;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;
using Random = UnityEngine.Random;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToRandomDir", story: "[Movement] move random dir [Min] to [Max] second [DirType]", category: "Action", id: "4c5541f7e69a8aa99ef6da7afda11462")]
public partial class MoveToRandomDirAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityMovement> Movement;
    [SerializeReference] public BlackboardVariable<float> Min;
    [SerializeReference] public BlackboardVariable<float> Max;
    [SerializeReference] public BlackboardVariable<RandomDirType> DirType;
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<Entity> Target;
    [SerializeReference] public BlackboardVariable<float> MaxAngle;
    
    private Vector2 _moveDir;
    private float _moveTime;
    private float _timer;

    protected override Status OnStart()
    {
        _timer = 0;
        // 몇 초동안 어느 방향으로 이동할지 랜덤으로 가지고 옴
        _moveTime = Random.Range(Min.Value, Max.Value);

        switch (DirType.Value)
        {
            case RandomDirType.Front:
                _moveDir = GetRandomRetreatDirection(true);
                break;
            case RandomDirType.Back:
                _moveDir = GetRandomRetreatDirection(false);
                break;
            case RandomDirType.Random:
                _moveDir = Random.insideUnitCircle.normalized;
                break;
        }
        
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        Movement.Value.SetMoveDirection(_moveDir);
        _timer += Time.deltaTime;

        return _timer >= _moveTime ? Status.Success : Status.Running;
    }

    protected override void OnEnd()
    {
    }

    private Vector2 GetRandomRetreatDirection(bool isFront)
    {
        // 1. Z, Y축은 무시하고 오직 X축 좌표만 가져옵니다.
        float currentX = Self.Value.transform.position.x;
        float targetX = Target.Value.transform.position.x;
        
        // 2. 타겟이 나보다 오른쪽에 있으면 오른쪽(1, 0), 왼쪽에 있으면 왼쪽(-1, 0)을 기본 전진 방향으로 잡습니다.
        Vector2 baseDirection = (targetX > currentX) ? Vector2.right : Vector2.left;
        
        // 3. isFront가 false라면(후진), 바라보는 방향을 정반대로 뒤집어줍니다.
        if (!isFront)
        {
            baseDirection = -baseDirection;
        }
        
        // 4. 지정된 각도 내에서 랜덤한 회전값을 뽑습니다. (BlackboardVariable이므로 .Value 사용)
        float randomAngle = Random.Range(-MaxAngle.Value, MaxAngle.Value);
        
        // 5. 계산된 기본 방향(좌 or 우)을 랜덤한 각도만큼 2D 회전시켜 최종 이동 벡터를 만듭니다.
        Vector2 finalDirection = Quaternion.Euler(0, 0, randomAngle) * baseDirection;
        
        return finalDirection.normalized;
    }

    [BlackboardEnum]
    public enum RandomDirType
    {
        Front,
        Back,
        Random,
    }
}