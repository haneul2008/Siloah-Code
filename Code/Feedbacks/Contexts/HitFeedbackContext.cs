using Code.Contexts.Combats;

namespace Feedbacks.Contexts
{
    public class HitFeedbackContext : FeedbackContext
    {
        public IDamageContext DamageContext { get; }
        public int Damage { get; }

        public HitFeedbackContext(IDamageContext damageContext, int damage)
        {
            DamageContext = damageContext;
            Damage = damage;
        }
    }
}
