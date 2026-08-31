namespace Code.Contexts.Combats
{
    public interface IKnockbackContext : IContext
    {
        public float KnockbackXDir { get; }
        public bool IsSelfKnockback { get; }
        public float KnockbackMultiplier { get; }
    }
}