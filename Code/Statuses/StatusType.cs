using System;

namespace Code.Statuses
{
    public enum StatusStackType
    {
        Stackable,
        NonStackable
    }
    
    public enum StatusType
    {
        STUN,
        SLOW,
        IGNITE,
        BURN,
        POISONING,
        GRAVITYSHIFT,
        SINK,
        INBUBBLE
    }
}