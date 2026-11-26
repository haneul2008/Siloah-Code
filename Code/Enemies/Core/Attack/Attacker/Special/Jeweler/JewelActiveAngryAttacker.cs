using Code.Combat;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Core.BossSystem.Bosses;
using Code.Entities.StatSystem;
using EventSystem;

namespace Code.Enemies.Core.Attack.Attacker.Special.Jeweler
{
    public class JewelActiveAngryAttacker : AbstractAttacker
    {
        private AbstractAttackerDataSO _attackerData;
        private JewelerBoss _jeweler;

        public override void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            base.Initialize(damageModule, enemy, damageStat, feedbackChannel);

            _jeweler = enemy as JewelerBoss;
        }

        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);

            _attackerData = attackerData;
        }

        public override void AttackTriggered()
        {
            Impulse(_attackerData);
            _jeweler.ActiveAngry();
        }

        public override void StartAttack()
        {
        }

        public override void EndAttack()
        {
            
        }
    }
}