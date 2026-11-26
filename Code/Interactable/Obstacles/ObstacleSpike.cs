using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Interactable.Obstacles
{
    public class ObstacleSpike : MonoBehaviour, IAttackSource, IAttackable
    {
        public UnityEvent OnAttackEvent;
        [SerializeField] private bool isChangeSpike = true;
        [SerializeField] private float nextChangeTime = 2.0f;
        [SerializeField] private float moveDuration = 0.25f;
        [SerializeField] private float moveDistance = 0.5f;
        [SerializeField] private Transform visualTrm;
        [SerializeField] private Collider checkCollider;

        [SerializeField] private int defaultDamage = 5;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private DetectorDataSO detectData;
        [SerializeField] private AttackDataSO attackData;

        public Transform AttackerTrm => transform;
        public IAttackSource Source => null;

        private float _lastChangeTime;
        private bool _isSpike;
        private DamageContext _damageContext;

        private void Awake()
        {
            _damageContext = new DamageContext(defaultDamage, this, this, attackData);
            _isSpike = !isChangeSpike;
        }

        private void Update()
        {
            if (Time.time > _lastChangeTime + nextChangeTime && isChangeSpike)
            {
                StateChange();
            }
        }

        private void StateChange()
        {
            _isSpike = !_isSpike;
            checkCollider.enabled = _isSpike;

            _lastChangeTime = Time.time;

            float moveYPos = _isSpike ? 0 : -moveDistance;
            visualTrm.DOLocalMoveY(moveYPos, moveDuration).SetEase(Ease.InSine);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isSpike) return;
            damageCaster.StartCasting();
            if (damageCaster.CastDamage(detectData, _damageContext, out _))
            {
                OnAttackEvent?.Invoke();
            }
        }
    }
}