using System.Collections;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Feedbacks.Decals;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;
using Random = UnityEngine.Random;

namespace Code.Interactable.Destructibles
{
    public class FallingObstacle : Destructible, IAttackSource, IAttackable, IPoolable
    {
        public UnityEvent OnExplosionEvent;

        [field:SerializeField] public PoolItemSO PoolItem { get; private set; }
        public GameObject GameObject => gameObject;
        public IAttackSource Source => null;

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

        private Pool _pool;
        private int _fallingLayer;
        private int _propLayer;
        private bool _hasLanded;
        private bool _hasReturned;
        private Coroutine _returnRoutine;

        public Transform AttackerTrm => transform;

        public void SetUpPool(Pool pool)
        {
            _pool = pool;
            _fallingLayer = gameObject.layer;
            _propLayer = LayerMask.NameToLayer("Prop");

            warningFeedbackDecal.SetSize(explosionDetectData.radius);
        }

        private void Explosion()
        {
            DamageContext context = new DamageContext(explosionDamage, this, this, explosionAttackData);

            damageCaster.StartCasting();
            damageCaster.CastDamage(explosionDetectData, context, out _);

            gameObject.layer = _propLayer;
            warningFeedbackDecal.SetActive(false);
            OnExplosionEvent?.Invoke();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_hasLanded || _hasReturned || IsDead || !isActiveAndEnabled) return;
            if (!(detector?.CheckTargetDetected(groundDetectData, out _) ?? false)) return;

            _hasLanded = true;
            _returnRoutine = StartCoroutine(ReturnAfterLanding());
            Explosion();
        }

        private IEnumerator ReturnAfterLanding()
        {
            yield return new WaitForSecondsRealtime(destroyCoolTime);
            yield return new WaitForSeconds(0.4f);

            var blinkDelay = new WaitForSeconds(0.13f);
            for (int i = 0; i < 2; i++)
            {
                visual.enabled = false;
                yield return blinkDelay;
                visual.enabled = true;
                yield return blinkDelay;
            }

            _returnRoutine = null;
            ReturnToPool();
        }

        protected override void HandleDeathEvent(IDamageContext context)
        {
            if (IsDead || _hasReturned) return;
            base.HandleDeathEvent(context);
            ReturnToPool();
        }

        private void ReturnToPool()
        {
            if (_hasReturned) return;
            _hasReturned = true;
            _pool?.Push(this);
        }

        private void OnDisable()
        {
            if (_returnRoutine == null) return;
            StopCoroutine(_returnRoutine);
            _returnRoutine = null;
        }

        public void ResetItem()
        {
            _hasLanded = false;
            _hasReturned = false;
            IsDead = false;
            gameObject.layer = _fallingLayer;
            rigidBody.linearVelocity = Vector3.zero;
            rigidBody.angularVelocity = Vector3.zero;
            _healthModule.SetUpHealth(_healthModule.MaxHealth);
            warningFeedbackDecal.SetActive(true);
            visual.enabled = true;
            visual.sprite = randomVisuals[Random.Range(0, randomVisuals.Length)];
        }
    }
}
