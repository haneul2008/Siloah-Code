using Code.Combat;
using Code.Enemies.Core.BossSystem.Bosses;
using Code.Entities.StatSystem;
using EventSystem;

namespace Code.Enemies.Core.Attack.Attacker.Special
{
    public class JewelActiveAngryAttacker : AbstractAttacker
    {
        private JewelerBoss _jeweler;

        public override void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            base.Initialize(damageModule, enemy, damageStat, feedbackChannel);

            _jeweler = enemy as JewelerBoss;
        }

        public override void StartAttack()
        {
            _jeweler.ActiveAngry();
        }

        public override void EndAttack()
        {
            
        }
    }
}