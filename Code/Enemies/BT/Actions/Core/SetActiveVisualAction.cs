using Code.Entities.Modules;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetActiveVisual", story: "set active [Visual] to [NewValue]", category: "Action", id: "889e98df60bd9ef45103b6cfe75424cc")]
public partial class SetActiveVisualAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityRenderer> Visual;
    [SerializeReference] public BlackboardVariable<bool> NewValue;

    protected override Status OnStart()
    {
        Visual.Value.gameObject.SetActive(NewValue.Value);
        // Visual.Value.visual.enabled = NewValue.Value;
        return Status.Success;
    }
}

