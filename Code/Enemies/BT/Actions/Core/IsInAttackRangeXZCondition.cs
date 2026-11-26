using Code.Entities;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsInAttackRangeXZ", story: "[TargetXZ] XZ is in [Self] range [DistanceXZ]", category: "Conditions", id: "730e37207d0377e641f5eca819f79758")]
public partial class IsInAttackRangeXZCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Entity> TargetXZ;
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<float> DistanceXZ;

    public override bool IsTrue()
    {
        Vector3 targetXZ = new Vector3(TargetXZ.Value.transform.position.x, 0f, TargetXZ.Value.transform.position.z);
        Vector3 selfXZ = new Vector3(Self.Value.transform.position.x, 0f, Self.Value.transform.position.z);
        float distance = Vector3.Distance(targetXZ, selfXZ);
        return distance <= DistanceXZ + TargetXZ.Value.CombatData.size / 2;
    }
}
