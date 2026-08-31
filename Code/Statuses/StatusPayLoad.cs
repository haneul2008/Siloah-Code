using System;

namespace Code.Statuses
{
    [Serializable]
    public struct StatusPayLoad
    {
        public StatusType StatusType;
        public float duration;
        public float value;
    }
}