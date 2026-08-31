using System;
using Code.Entities.Modules;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ShakeVisual", story: "[Renderer] shake for [newValue] second", category: "Action", id: "72b5f9f2b1fe704c1ae95e3e92930d7e")]
public partial class ShakeVisualAction : Action
{
    [SerializeReference] public BlackboardVariable<EntityRenderer> Renderer;
    [SerializeReference] public BlackboardVariable<float> NewValue;
    [SerializeReference] public BlackboardVariable<float> ShakeSpace;

    private float _timer;
    
    protected override Status OnStart()
    {
        _timer = 0;
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        _timer += Time.deltaTime;
        
        if (_timer >= NewValue)
            return Status.Success;
        
        return Status.Running;
    }
}
