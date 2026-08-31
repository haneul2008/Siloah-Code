using Code.Enemies.Core.BossSystem;
using System;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsActiveBoss", story: "is active [Self] for boss", category: "Conditions", id: "e4b542cf4f06b60304623909562c23be")]
public partial class IsActiveBossCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Boss> Self;

    public override bool IsTrue()
    {
        return Self.Value.IsActiveAI;
    }
}
