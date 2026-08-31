using System;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Detectors;
using Code.Effects;
using Code.Extensions;
using Code.Skills.Core;
using DG.Tweening;
using UnityEngine;

namespace Code.Skills.ActiveSkills.WaterSouls.WaveSkills
{
    public class Wave : SkillSummon<WaveSkillDataSO>, IAttackable
    {
        public Transform AttackerTrm => transform;

        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private PlayParticleVFX waveEffect;
        [SerializeField] private PlayParticleVFX burstEffect;

        private Tween _transitionTween;
        
        public override void SetUp(SkillSummonContext context)
        {
            base.SetUp(context);
            
            Vector3 size = waveEffect.transform.localScale;
            size.z = 0;
            waveEffect.transform.localScale = size;
            
            waveEffect.PlayVFX(context.Position, Quaternion.identity);
            damageCaster.StartCasting();
            TransitionTo(1, _castedData.transitionDuration);
        }

        public override void Release()
        {
            base.Release();

            _transitionTween?.Kill();
            
            TransitionTo(0, _castedData.transitionDuration, () => waveEffect.StopVFX());

            burstEffect.PlayVFX(transform.position, Quaternion.identity);
            burstEffect.transform.SetParent(null); //나중에 리팩토링 필요

            DOVirtual.DelayedCall(_castedData.burstDelay, () =>
            {
                Destroy(burstEffect.gameObject);
                Destroy(gameObject);
            });
        }

        private void OnDestroy()
        {
            _transitionTween?.Kill();
        }

        private void OnTriggerEnter(Collider other)
        {
            if(other.gameObject.IsSameLayer(_castedData.targetLayer) == false) return;

            damageCaster.ApplyDamageAndKnockBack(other.transform, _damageContext, out _);
        }

        private void TransitionTo(float zEndValue, float duration, Action onComplete = null)
        {
            _transitionTween = waveEffect.transform.DOScaleZ(zEndValue, duration).OnComplete(() => onComplete?.Invoke());
        }
    }
}