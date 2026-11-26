using System;
using UnityEngine.Serialization;

namespace Code.Statuses
{
    [Serializable]
    public struct StatusPayLoad
    {
        public StatusPayLoad(StatusType statusType, float duration, float value)
        {
            this.statusType = statusType;
            this.duration = duration;
            this.value = value;
        }

        public StatusType statusType;
        public float duration;
        public float value;
    }
}
