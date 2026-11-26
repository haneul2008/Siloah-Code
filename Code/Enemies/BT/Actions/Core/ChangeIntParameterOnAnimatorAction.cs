using Code.Entities.Modules;
using Code.Utility.Properties;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Change int parameter on animator", story: "Set [parameter] to [intValue] on [animator]", category: "Action", id: "cc25d181d43a8d5fed7bc05501630681")]
public partial class ChangeIntParameterOnAnimatorAction : Action
{
    [SerializeReference] public BlackboardVariable<PropertyDataSO> Parameter;
    [SerializeReference] public BlackboardVariable<int> IntValue;
    [SerializeReference] public BlackboardVariable<EntityAnimator> Animator;

    protected override Status OnStart()
    {
        Animator.Value.SetParam(Parameter.Value, IntValue.Value);
        return Status.Success;
    }
}

