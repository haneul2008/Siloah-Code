using Ami.BroAudio;
using Assets.Code.Enemies.Core.Attack.AttackerData.Special.Turtle;
using Code.Enemies.Core.Attack.Attacker;
using Code.Enemies.Core.Attack.AttackerData;
using UnityEngine;

namespace Assets.Code.Enemies.Core.Attack.Attacker.Special.Turtles
{
    public class TurtleSpinAttacker : CasterAttacker
    {
        private TurtleSpinAttackerDataSO _attackerData;

        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);
            
            _attackerData = attackerData as TurtleSpinAttackerDataSO;
            Debug.Assert(_attackerData != null, $"Attack data is not turtle spin attacker data");
        }

        public override void StartAttack()
        {
            PlayEffect(_attackerData);
            Impulse(_attackerData);
        }

        public override void AttackTriggered()
        {
            CastDamage();

            if (_attackerData.soundId.IsValid())
                BroAudio.Play(_attackerData.soundId);
        }

        public override void EndAttack()
        {
            
        }
    }
}