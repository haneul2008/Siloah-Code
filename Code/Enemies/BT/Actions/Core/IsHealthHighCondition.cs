using Code.Enemies.Core;
using System;
using Code.Enemies.Core.EnemyModules;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsHealthHigh", story: "Is [Self] health at or higher [Threshold]", category: "Conditions", id: "bb73a8ac426a9b8f8c12b5bc122d28d8")]
public partial class IsHealthHighCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<int> Threshold;

    public override bool IsTrue()
    {
        EnemyHealth enemyHealth = Self.Value.GetModule<EnemyHealth>();
        return enemyHealth.CurrentHealth > Threshold.Value;
    }
}
