using Code.Souls.Core;
using EventSystem;

namespace Code.Core.EventSystem
{
    public static class SoulEvents
    {
        public static readonly SoulGainEvent SoulGainEvent = new SoulGainEvent();
    }

    public class SoulGainEvent : GameEvent
    {
        public SoulDataSO targetSoul;

        public SoulGainEvent Initializer(SoulDataSO targetSoul)
        {
            this.targetSoul = targetSoul;
            return this;
        }
    }
}