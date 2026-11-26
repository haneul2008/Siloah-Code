using UnityEngine;

namespace Code.Enemies.Core.Attack.Attacker
{
    public class CollisionAttacker : CasterAttacker
    {
        protected bool _isCasting;
        private float _timer;
        
        private const float CastTime = 2f;
        
        public override void AttackTriggered()
        {
            _isCasting = true;
            damageCaster.StartCasting();
        }

        protected virtual void Update()
        {
            if (_isCasting == false) return;

            CastDamage();

            _timer += Time.deltaTime;
            if (_timer >= CastTime)
            {
                damageCaster.StartCasting();
                _timer = 0;
            }
        }

        public override void EndAttack()
        {
            _isCasting = false;
        }
    }
}