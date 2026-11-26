using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Entities.StatSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    public class PurpleBeam : MonoBehaviour, IAttackSource, IAttackable
    {
        public IAttackSource Source { get; set; }
        
        [SerializeField] private List<ParticleSystem> beamParticle;

        [Header("Attack")]
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private List<DetectorDataSO> detectorDatas;
        [SerializeField] private AttackDataSO attackData;
        [SerializeField] private DamageModule damageModule;
        [SerializeField] private StatSO damageStat;
        [SerializeField] private float attackSpace = 0.5f;
        [SerializeField] private bool isAngryBeam;

        private Coroutine _attackCoroutine;

        public Transform AttackerTrm => transform;

        public void SetUp(List<DetectorDataSO> detectorDatas, AttackDataSO attackData)
        {
            this.detectorDatas = detectorDatas;
            this.attackData = attackData;
        }

        public void HandleStartAttack(bool isAngry)
        {
            if (_attackCoroutine != null) return;
            if (isAngry != isAngryBeam) return;

            foreach (ParticleSystem particle in beamParticle)
                particle.Play();

            _attackCoroutine = StartCoroutine(AttackCoroutine());
        }

        public void HandleEndAttack(bool isAngry)
        {
            if (isAngry != isAngryBeam) return;

            foreach (ParticleSystem particle in beamParticle)
                particle.Stop(true);

            if (_attackCoroutine == null) return;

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
            DamageContext damageContext = damageModule.GetDamageContext(
                damageStat, attackData, this, this, out var isCritical);

            for (int i = 0; i < detectorDatas.Count; i++)
            {
                damageCaster.StartCasting();
                damageCaster.CastDamage(detectorDatas[i], damageContext, out _);
            }
        }
    }
}