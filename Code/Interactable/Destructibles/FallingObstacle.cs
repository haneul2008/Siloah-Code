using System;
using System.Threading.Tasks;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Code.Entities.Modules;
using DG.Tweening;
using Feedbacks.Decals;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Code.Interactable.Destructibles
{
    public class FallingObstacle : Destructible, IAttackSource, IAttackable
    {
        public UnityEvent OnExplosionEvent;

        [SerializeField] private Rigidbody rigidBody;
        [SerializeField] private float destroyCoolTime = 15f;

        [Header("Explosion")] [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private DetectorDataSO explosionDetectData;
        [SerializeField] private AttackDataSO explosionAttackData;
        [SerializeField] private int explosionDamage = 20;

        [Header("Ground")] [SerializeField] private DetectorDataSO groundDetectData;
        [SerializeField] private TargetDetector detector;

        [Header("Visual")]
        [SerializeField] private WarningFeedbackDecal warningFeedbackDecal;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] private Sprite[] randomVisuals; 

        private EntityRenderer _renderer;
        
        private int _PropLayer;

        public Transform AttackerTrm => transform;

        protected override void Awake()
        {
            _PropLayer = LayerMask.NameToLayer("Prop");
            base.Awake();

            warningFeedbackDecal.SetSize(explosionDetectData.radius);
            warningFeedbackDecal.SetActive(true);
            
            _renderer = GetModule<EntityRenderer>();
            Debug.Assert(_renderer != null, $"entity renderer is not found : {name}");
        }

        private void OnEnable()
        {
            visual.sprite = randomVisuals[Random.Range(0, randomVisuals.Length)];
        }

        private void Explosion()
        {
            DamageContext context = new DamageContext(explosionDamage, this, this, explosionAttackData);

            damageCaster.StartCasting();
            damageCaster.CastDamage(explosionDetectData, context, out _);

            gameObject.layer = _PropLayer;
            OnExplosionEvent?.Invoke();

            warningFeedbackDecal.SetActive(false);
        }

        private async void OnCollisionEnter(Collision collision)
        {
            if (detector?.CheckTargetDetected(groundDetectData, out _) ?? false)
            {
                Explosion();
                
                try
                {
                    await AutoDestroy();
                    await _renderer.StartDestroyEffect();
                }
                catch (Exception e)
                {
                    Debug.Log(e);
                }
                
                IsDead = true;
                gameObject.SetActive(false);
            }
        }

        private Task AutoDestroy()
        {
            try
            {
                var tcs = new TaskCompletionSource<bool>();
                DOVirtual.DelayedCall(destroyCoolTime, () => tcs.TrySetResult(true));
                return tcs.Task;
            }
            catch (Exception exception)
            {
                return Task.FromException(exception);
            }
        }
    }
}