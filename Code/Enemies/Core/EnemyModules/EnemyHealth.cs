using Code.Combat;
using Code.Contexts.Combats;
using Code.Utility;

namespace Code.Enemies.Core.EnemyModules
{
    public class EnemyHealth : StatBasedHealth, IEnemyDataSettable
    {
        private Enemy _enemy;
        private bool _isDamageWithSoul;
        
        public void SetEnemyData(EnemyDataSO enemyData)
        {
            MaxHealth = (int)_statCompo.GetBaseValue(healthStat);
            SetUpHealth(MaxHealth);

            _enemy = _owner as Enemy;
            _isDamageWithSoul = enemyData.isDamageWithSoul;
        }

        public override bool TakeDamage(IDamageContext context)
        {
            if (CanDamageable == false) return false;

            int finalDamage = _isDamageWithSoul 
                ? CombatUtility.CalculateDamageWithSoul(context, _damageable, _enemy.GetSoulType()) 
                : CombatUtility.CalculateDamage(context, _damageable);
            
            SetCurrentHealth(CurrentHealth - finalDamage, context);
            OnHitEvent?.Invoke(context, finalDamage);
            return true;
        }
    }
}
