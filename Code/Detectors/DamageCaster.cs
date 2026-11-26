using Code.Combat;
using Code.Combat.Attacks;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Detectors.Datas;
using Code.Detectors.Detections;
using EventSystem;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code.Detectors
{
    public class DamageCaster : DetectController
    {
        [SerializeField] private GameEventChannelSO combatChannel;

        private HashSet<Transform> _hitObjects;
        private HashSet<IDamageable> _hits;
        private Dictionary<IDamageable, Vector3> _hitPoints;
        private bool _isExcludeSource;

        protected override void Awake()
        {
            base.Awake();
            _hitObjects = new HashSet<Transform>();
            _hits = new HashSet<IDamageable>();
            _hitPoints = new Dictionary<IDamageable, Vector3>();
        }

        public virtual bool ApplyDamageAndKnockBack(Transform target, DamageContext damageContext, out IDamageable result)
        {
            result = null;
            bool hasApplyDamage = false;

            if (_hitObjects.Contains(target) || TryExcludeSource(target, damageContext.Source)) return false;

            if (target.TryGetComponent(out IDamageable damageable))
            {
                result = damageable;
                hasApplyDamage = damageable.TakeDamage(damageContext);
            }

            if (target.TryGetComponent(out IKnockBackable knockBackable))
            {
                float xDirection;

                if (damageContext.IsSelfKnockback)
                    xDirection = damageContext.KnockbackXDir;
                else
                {
                    Vector3 attackerPos = damageContext.Attacker.AttackerTrm.position;
                    xDirection = target.position.x - attackerPos.x;
                }

                if (damageContext.AttackData.knockBackData)
                    knockBackable.KnockBack(damageContext.AttackData.knockBackData, xDirection, damageContext.KnockbackMultiplier);
            }

            return hasApplyDamage;
        }

        private bool TryExcludeSource(Transform target, IAttackSource source)
        {
            if (_isExcludeSource == false || source is MonoBehaviour mono == false) return false;

            return mono.transform == target;
        }

        public void StartCasting()
        {
            _hitObjects.Clear();
            _hitPoints.Clear();
        }

        public bool TryGetHitPoint(IDamageable target, out Vector3 hitPoint)
            => _hitPoints.TryGetValue(target, out hitPoint);

        public void Mark(Transform damageableTrm) => _hitObjects.Add(damageableTrm);

        public bool CastDamage(DetectorDataSO detectorData, DamageContext damageContext, out HashSet<IDamageable> hits)
        {
            _hits.Clear();

            _isExcludeSource = detectorData.isExcludeSource;

            var contexts = Detect(detectorData);

            var detectContexts = contexts as DetectContext[] ?? contexts.ToArray();

            foreach (var context in detectContexts)
            {
                Transform target = context.Collider.transform;
                Vector3 hitPoint = context.Collider.ClosestPoint(transform.position);
                bool hasAppliedDamage = ApplyDamageAndKnockBack(target, damageContext, out IDamageable damageable);

                if (damageable != null)
                    _hitObjects.Add(target);

                if (!hasAppliedDamage) continue;

                _hits.Add(damageable);
                _hitPoints[damageable] = hitPoint;
            }

            bool hasHit = _hits.Count > 0;

            hits = _hits;
            combatChannel.RaiseEvent(CombatEvents.AttackSuccessEvent.Initializer(damageContext, hits));
            return hasHit;
        }
    }
}
