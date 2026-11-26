using EventSystem;
using Feedbacks.Contexts;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ImpulseCamera", story: "impulse [Data] by [Channel]", category: "Action", id: "887686f6cf7b39d70a3ccd3ee53f5552")]
public partial class ImpulseCameraAction : Action
{
    [SerializeReference] public BlackboardVariable<ImpulseFeedbackDataSO> Data;
    [SerializeReference] public BlackboardVariable<GameEventChannelSO> Channel;

    protected override Status OnStart()
    {
        // todo 임시 게임패드 진동 스크립트 추가
        
        var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(Data.Value);
        Channel.Value.RaiseEvent(evt);
        return Status.Success;
    }
}

