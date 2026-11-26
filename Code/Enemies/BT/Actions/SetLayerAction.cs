using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "SetLayer", story: "Set [targetObject] to [layer]", category: "Action", id: "9b3c4b949de270d2b6e3d2a43099e045")]
public partial class SetLayerAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> TargetObject;
    [SerializeReference] public BlackboardVariable<string> Layer;

    protected override Status OnStart()
    {
        int layer = LayerMask.NameToLayer(Layer.Value);
        TargetObject.Value.layer = layer;
        return Status.Success;
    }
}

