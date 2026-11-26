using System;
using UnityEngine.Events;

namespace Code.Skills.Core
{
    public interface ICooldownable
    {
        public event Action OnCoolDownCompleteEvent;
        public event Action OnCoolDownStartEvent;
        
        public float Cooldown { get; }
        public float CooldownTimer { get; }
        public bool IsCoolDown { get; }
    }
}