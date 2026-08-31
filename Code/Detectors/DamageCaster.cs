using System.Collections.Generic;
using System.Linq;
using Code.Combat;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Detectors.Datas;
using Code.Detectors.Detections;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Detectors
{
    public class DamageCaster : DetectController
    {
        private HashSet<Transform> _hitObjects;
        private HashSet<IDamageable> _hits;
        private Dictionary<IDamageable, Vector3> _hitPoints;

        public UnityEvent OnSuccessDamage;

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

            if(_hitObjects.Contains(target)) return false;
            
            if (target.TryGetComponent(out IDamageable damageable))
            {
                damageable.TakeDamage(damageContext);
                result = damageable;
                hasApplyDamage = true;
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

            if (hasApplyDamage)
                OnSuccessDamage.Invoke();
            return hasApplyDamage;
        }
        
        public void StartCasting()
        {
            _hitObjects.Clear();
            _hitPoints.Clear();
        }

        public bool TryGetHitPoint(IDamageable target, out Vector3 hitPoint)
            => _hitPoints.TryGetValue(target, out hitPoint);

        public bool CastDamage(DetectorDataSO detectorData, DamageContext damageContext, out HashSet<IDamageable> hits)
        {
            _hits.Clear();
            int count = _hitObjects.Count;
            
            var contexts= Detect(detectorData);

            var detectContexts = contexts as DetectContext[] ?? contexts.ToArray();
            
            foreach (var context in detectContexts)
            {
                Transform target = context.Collider.transform;
                Vector3 hitPoint = context.Collider.ClosestPoint(transform.position);
                if (ApplyDamageAndKnockBack(target, damageContext, out IDamageable damageable) == false) continue;
                _hits.Add(damageable);
                _hitObjects.Add(target);
                _hitPoints[damageable] = hitPoint;
            }

            hits = _hits;
            return _hitObjects.Any() && count != _hitObjects.Count;
        }
    }
}
