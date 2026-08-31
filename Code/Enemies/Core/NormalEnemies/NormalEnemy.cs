using System.Collections;
using Code.Combat.Attacks;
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
        private bool _deferHitReactionToKnockback;
        private bool _ignoreKnockbackWhileInvincible;
        private bool _suppressHitState;
        private EnemyHitReactionGrade _hitReactionGrade;
        private Coroutine _invincibilityCoroutine;
        
        public GameObject GameObject => gameObject;
        public bool IsInBattle { get; private set; }
        public EnemySpawnType SpawnType { get; set;}

        protected override void AfterTakeDamage()
        {
            // Static enemies reject physical knockback, but should still halt immediately
            // before entering the same hit-state reaction as other enemies.
            if (_movement.IsStatic)
                _movement.StopMovement();

            if (_deferHitReactionToKnockback || _suppressHitState)
                return;

            var stateVar = GetBlackboardVariable<EnemyStateEnum>("CurrentState");
            
            if (stateVar.Value == EnemyStateEnum.AIRBONE)
                return;
            
            StateChannel.SendEventMessage(EnemyStateEnum.HIT);
        }

        public override void TakeDamage(IDamageContext context)
        {
            if (IsInBattle == false)
                return;

            _suppressHitState = _hitReactionGrade == EnemyHitReactionGrade.Unflinching
                                && context.AttackData?.attackType != AttackType.Power;

            KnockBackDataSO knockBackData = context.AttackData?.knockBackData;
            _deferHitReactionToKnockback = context is IKnockbackContext knockbackContext
                                            && CheckCanKnockback(knockBackData, knockbackContext.KnockbackMultiplier);
            base.TakeDamage(context);
        }

        public override void SetUpData(EnemyDataSO enemyData)
        {
            _hitReactionGrade = enemyData.hitReactionGrade;
            base.SetUpData(enemyData);
        }
        
        protected override void HandleDeathEvent()
        {
            _suppressHitState = false;
            AfterTakeDamage();
            base.HandleDeathEvent();
        }

        public override void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier)
        {
            if (!IsInBattle || _ignoreKnockbackWhileInvincible) return;

            if (!CheckCanKnockback(knockBackData, knockbackMultiplier))
            {
                _deferHitReactionToKnockback = false;
                return;
            }
            
            base.KnockBack(knockBackData, xDirection, knockbackMultiplier);

            _deferHitReactionToKnockback = false;

            if (knockBackData.useAirBone || _movement.IsGrounded == false)
                StateChannel.SendEventMessage(EnemyStateEnum.AIRBONE);
            else
                StateChannel.SendEventMessage(EnemyStateEnum.HIT);
        }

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
        
        public override void DestroySelf() => _pool.Push(this);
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
            IsDead = false;
            _suppressHitState = false;
            SetIsInBattle(false);
            ClearInvincibility();
            _movement.ResetAirborneKnockback();

            // MaterialPropertyBlock values survive SetActive(false) and therefore pooling.
            // Clear transient effects such as the upgrade totem outline before reuse.
            GetModule<ShaderPropertyModule>()?.ClearValues();
            
            //임시
            StatusModule statusModule = GetModule<StatusModule>();
            statusModule.Initialize(this);
        }
    }
}
