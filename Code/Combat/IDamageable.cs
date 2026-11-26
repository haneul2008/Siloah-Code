using Code.Contexts.Combats;

namespace Code.Combat
{
    public interface IDamageable
    {
        // 피격을 처리했으면 true, 무적 또는 대상 조건으로 거부했으면 false.
        public bool TakeDamage(IDamageContext context);
    }
}
