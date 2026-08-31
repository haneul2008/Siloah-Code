using Code.Enemies.Core;
using EventSystem;
using GondrLib.ObjectPool.RunTime;
using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "PlayEffect", story: "play [Effect] at [Self] [Pos] by [Channel]", category: "Action", id: "0deef74f2a7a14658265c1d04f0fcdd7")]
public partial class PlayEffectAction : Action
{
    [SerializeReference] public BlackboardVariable<PoolItemSO> Effect;
    [SerializeReference] public BlackboardVariable<Enemy> Self;
    [SerializeReference] public BlackboardVariable<Vector3> Pos;
    [SerializeReference] public BlackboardVariable<GameEventChannelSO> Channel;

    protected override Status OnStart()
    {
        var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
            Effect, Self.Value.transform.position + Pos.Value, Quaternion.identity);
        Channel.Value.RaiseEvent(evt);
        
        return Status.Success;
    }
}