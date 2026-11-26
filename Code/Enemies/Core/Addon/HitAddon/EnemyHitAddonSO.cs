using Code.Contexts.Combats;

namespace Code.Enemies.Core.Addon.HitAddon
{
    public abstract class EnemyHitAddonSO : EnemyAddonSO
    {
        public abstract void HitFeedback(ref IDamageContext context);
    }
}