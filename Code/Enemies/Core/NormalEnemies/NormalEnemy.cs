using System;
using System.Collections;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Enemies.Core.Spawner;
using Code.Statuses;
using Code.Utility.Properties.Shaders;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Code.Enemies.Core.NormalEnemies
{
    public class NormalEnemy : Enemy, IPoolable
    {
        [field:SerializeField] public PoolItemSO PoolItem { get; private set; }

        private Pool _pool;
        private bool _ignoreKnockbackWhileInvincible;
        private Coroutine _invincibilityCoroutine;
        
        public GameObject GameObject => gameObject;
        public bool IsInBattle { get; private set; }
        public EnemySpawnType SpawnType { get; set;}

        public event Action<NormalEnemy> OnDespawned;

        public override bool TakeDamage(IDamageContext context)
        {
            if (IsInBattle == false)
                return false;

            return base.TakeDamage(context);
        }

        protected override bool CanApplyKnockback(KnockBackDataSO knockBackData, float knockbackMultiplier)
            => IsInBattle && !_ignoreKnockbackWhileInvincible;

        public override bool CheckCanKnockback(KnockBackDataSO knockBackData, float knockbackMultiplier)
        {
            // 완전 면역은 static 대상 넉백 허용 옵션보다 항상 우선한다.
            if (IsKnockbackImmune)
                return false;

            if (base.CheckCanKnockback(knockBackData, knockbackMultiplier))
                return true;

            return _movement.IsStatic
                   && knockBackData != null
                   && knockBackData.canKnockbackStatic
                   && !Mathf.Approximately(knockbackMultiplier, 0f);
        }
        
        public void ForceKillEnemy()
        {
            if (IsDead) return;

            _healthModule.ForceKill();
        }

        public override void DestroySelf()
        {
            EnemySpawner?.CancelSpawn();
            _healthModule.ForceKill();
            OnDespawned?.Invoke(this);
            _pool.Push(this);
        }
        public void SetUpPool(Pool pool) => _pool = pool;
        public void SetIsInBattle(bool isInBattle) => IsInBattle = isInBattle;

        public void SetInvincible(float duration)
        {
            ClearInvincibility();

            if (duration <= 0f)
                return;

            _healthModule.CanDamageable = false;
            _ignoreKnockbackWhileInvincible = true;
            _invincibilityCoroutine = StartCoroutine(InvincibilityCoroutine(duration));
        }

        private IEnumerator InvincibilityCoroutine(float duration)
        {
            yield return new WaitForSeconds(duration);

            _healthModule.CanDamageable = true;
            _ignoreKnockbackWhileInvincible = false;
            _invincibilityCoroutine = null;
        }

        private void ClearInvincibility()
        {
            if (_invincibilityCoroutine != null)
            {
                StopCoroutine(_invincibilityCoroutine);
                _invincibilityCoroutine = null;
            }

            _healthModule.CanDamageable = true;
            _ignoreKnockbackWhileInvincible = false;
        }
        
        public void ResetItem()
        {
            EnemySpawner?.CancelSpawn();
            IsDead = false;
            IsDeathSpawnSuppressed = false;
            _suppressHitState = false;
            _deferHitReactionToKnockback = false;
            SetIsInBattle(false);
            ClearInvincibility();
            _movement.ResetAirborneKnockback();
            
            GetModule<ShaderPropertyModule>()?.ClearValues();
            
            //임시
            StatusModule statusModule = GetModule<StatusModule>();
            statusModule.Initialize(this);
        }
    }
}
