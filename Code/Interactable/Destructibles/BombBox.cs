using System.Collections;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using DG.Tweening;
using Feedbacks.Decals;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable.Destructibles
{
    public class BombBox : Destructible, IAttackable
    {
        public UnityEvent<BombBox, HashSet<IDamageable>> OnExplosionEvent;
        
        [Header("Explosion")]
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private DetectorDataSO explosionDetectData;
        [SerializeField] private AttackDataSO explosionAttackData;
        [SerializeField] private int explosionDamage = 40;
        
        [Header("Visual")]
        [SerializeField] private float bombDelayTime = 4.0f;
        [SerializeField] private float minBlinkTime = 0.1f;
        [SerializeField] private float scaleUpValue = 1.2f;
        [SerializeField] private SpriteRenderer propSpriter;
        [SerializeField] private HealthModule health;
        [SerializeField] private Color warningColor;
        [SerializeField] private WarningFeedbackDecal warningFeedbackDecal;

        private bool _isIgnited;
        
        public Transform AttackerTrm => transform;

        protected override void Awake()
        {
            base.Awake();
            warningFeedbackDecal.SetActive(false);
        }

        protected override void HandleHitEvent(IDamageContext damageContext, int finalDamage)
        {
            if (_isIgnited || IsDead) return;

            _isIgnited = true;
            health.CanDamageable = false;
            StartCoroutine(BombDelayCoroutine(damageContext.Source));

            warningFeedbackDecal.SetSize(explosionDetectData.radius);
            warningFeedbackDecal.SetActive(true);
            
            base.HandleHitEvent(damageContext, finalDamage);
        }

        private IEnumerator BombDelayCoroutine(IAttackSource source)
        {
            float nextDelay = bombDelayTime;
            Vector3 originalScale = propSpriter.transform.localScale;
            Vector3 scaleUpSize = propSpriter.transform.localScale * scaleUpValue;
            while (nextDelay > 0.5f)
            {
                float delay = Mathf.Max(nextDelay / 8.0f, minBlinkTime);
                
                Sequence seq = DOTween.Sequence();
                seq.Append(propSpriter.DOColor(warningColor, delay / 2f));
                seq.Join(propSpriter.transform.DOScale(scaleUpSize, delay / 2).SetEase(Ease.OutCubic));
                seq.Append(propSpriter.DOColor(Color.white, delay / 2f));
                seq.Join(propSpriter.transform.DOScale(originalScale, delay / 2).SetEase(Ease.OutCubic));
                
                yield return new WaitForSeconds(delay);
                nextDelay -= delay;
            }
            
            DamageContext context = new DamageContext(explosionDamage, source, this, explosionAttackData);
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(explosionDetectData, context, out HashSet<IDamageable> hits);

            OnExplosionEvent?.Invoke(this, hits);
            
            warningFeedbackDecal.SetActive(false);
            
            health.CanDamageable = true;
            base.HandleDeathEvent(null);
        }
    }
}
