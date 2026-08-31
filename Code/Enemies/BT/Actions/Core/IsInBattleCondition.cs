using Code.Enemies.Core;
using System;
using Code.Enemies.Core.NormalEnemies;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "IsInBattle", story: "is in battle [Self]", category: "Conditions", id: "db9d782ff2914525c2b8fd15c44a077e")]
public partial class IsInBattleCondition : Condition
{
    [SerializeReference] public BlackboardVariable<Enemy> Self;

    public override bool IsTrue()
    {
        if (Self.Value is NormalEnemy enemy)
        {
            return enemy.IsInBattle;
        }

        return false;
    }
}
