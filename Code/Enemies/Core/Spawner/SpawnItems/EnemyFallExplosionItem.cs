using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Detectors.Datas;
using Feedbacks.Decals;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Enemies.Core.Spawner.SpawnItems
{
    public class EnemyFallExplosionItem : MonoBehaviour, IAttackable, IPoolable
    {
        public UnityEvent OnExplosionEvent;
        
        [field: SerializeField] public PoolItemSO PoolItem { get; private set; }

        [SerializeField] private DetectorDataSO explosionDetectData;
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private AttackDataSO explosionAttackData;
        [SerializeField] private int damage = 30;
        
        [Header("Warning Decal")]
        [SerializeField] private WarningFeedbackDecal warningDecal;
        public GameObject GameObject => gameObject;
        public Transform AttackerTrm => transform;

        private Pool _myPool;
        private bool _isReturned;
        public void SetUpPool(Pool pool)
        {
            _myPool = pool;
        }

        public void ResetItem()
        {
            _isReturned = false;
            warningDecal.SetActive(false);
        }

        public void OnSpawn(Vector3 spawnPos)
        {
            warningDecal.SetActive(true);
            warningDecal.SetSize(explosionDetectData.radius);

            transform.position = spawnPos;
        }

        public void Explosion(IAttackSource source)
        {
            DamageContext context = CreateContext(source);
            
            damageCaster.StartCasting();
            damageCaster.CastDamage(explosionDetectData, context, out _);
            
            OnExplosionEvent?.Invoke();
        }

        private DamageContext CreateContext(IAttackSource source)
        {
            return new DamageContext(damage, source, this, explosionAttackData);
        }

        public void ReturnItem()
        {
            if (_isReturned) return;
            _isReturned = true;
            warningDecal.SetActive(false);
            _myPool.Push(this);
        }
    }
}
