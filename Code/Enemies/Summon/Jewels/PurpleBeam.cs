using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Entities.StatSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    public class PurpleBeam : MonoBehaviour, IAttackSource, IAttackable
    {
        [SerializeField] private List<ParticleSystem> beamParticle;
        
        [Header("Attack")]
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private DetectorDataSO detectorData;
        [SerializeField] private AttackDataSO attackData;
        [SerializeField] private DamageModule damageModule;
        [SerializeField] private StatSO damageStat;
        [SerializeField] private float attackSpace = 0.5f;

        // private bool _isAttacking;
        private Coroutine _attackCoroutine;

        public Transform AttackerTrm => transform;
        
        public void HandleStartAttack()
        {
            if (_attackCoroutine != null) return;
            
            foreach (ParticleSystem particle in beamParticle)
                particle.Play();

            // _isAttacking = true;
            _attackCoroutine = StartCoroutine(AttackCoroutine());
        }

        public void HandleEndAttack()
        {
            foreach (ParticleSystem particle in beamParticle)
                particle.Stop(true);
            
            // _isAttacking = false;
            StopCoroutine(_attackCoroutine);
            _attackCoroutine = null;
        }

        private IEnumerator AttackCoroutine()
        {
            float timer = 0;
            while (true)
            {
                timer += Time.deltaTime;

                if (timer >= attackSpace)
                {
                    timer = 0;
                    Attack();
                }
                
                yield return null;
            }
        }

        private void Attack()
        {
            damageCaster.StartCasting();
            
            DamageContext damageContext = damageModule.GetDamageContext(
                damageStat, attackData, this, this,  out var isCritical);
            damageCaster.CastDamage(detectorData, damageContext, out _);
        }
    }
}