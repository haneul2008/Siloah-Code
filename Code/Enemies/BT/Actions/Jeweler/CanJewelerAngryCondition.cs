using Code.Enemies.Core.BossSystem.Bosses;
using System;
using Code.Combat;
using Unity.Behavior;
using UnityEngine;

[Serializable, Unity.Properties.GeneratePropertyBag]
[Condition(name: "CanJewelerAngry", story: "can [Jeweler] angry", category: "Conditions", id: "ff0dbc1394f195adae5029439dea302f")]
public partial class CanJewelerAngryCondition : Condition
{
    [SerializeReference] public BlackboardVariable<JewelerBoss> Jeweler;

    private HealthModule _healthModule;
    
    public override bool IsTrue()
    {
        bool isHalfHp =  (float)_healthModule.CurrentHealth / _healthModule.MaxHealth <= 0.5f;

        return Jeweler.Value.IsAngry == false && isHalfHp;
    }

    public override void OnStart()
    {
        _healthModule = Jeweler.Value.GetModule<HealthModule>();
    }
}
