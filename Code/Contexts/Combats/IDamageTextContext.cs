using UnityEngine;

namespace Code.Contexts.Combats
{
    public interface IDamageTextContext
    {
        public Color ForceColor { get; }
        public bool IsCritical { get; }
    }
}