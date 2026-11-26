using Code.Combat;
using Code.Combat.KnockBacks;
using Code.Contexts.Combats;
using Code.Entities.Modules;
using Code.Modules;
using Code.Souls.Core;
using Code.Statuses;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Entities
{
    public abstract class Entity : ModuleOwner, IDamageable, IKnockBackable, IStatusHandler
    {
        public EntityCombatDataSO CombatData { get; private set; }

        protected EntityMovement _movement;
        protected HealthModule _healthModule;

        public bool IsDead { get; set; }
        public bool CanKnockback { get; set; } = true;
        public StatusModule StatusCompo { get; private set; }

        public UnityEvent<int> OnHitEvent;
        public UnityEvent<Entity> OnDeadEvent;

        public override void Initialize()
        {
            base.Initialize();

            _healthModule = GetModule<HealthModule>();
            _movement = GetModule<EntityMovement>();
            StatusCompo = GetModule<StatusModule>();

            Debug.Assert(_healthModule != null, $"Health is null : {gameObject.name}");
            Debug.Assert(_movement != null, $"Movement is null : {gameObject.name}");
            Debug.Assert(StatusCompo != null, $"StatusModule is null : {gameObject.name}");
        }

        protected override void AfterInitialize()
        {
            base.AfterInitialize();
            _healthModule.OnDeadEvent.AddListener(HandleDeathEvent);
            _healthModule.OnHitEvent.AddListener(HandleHitEvent);
            _movement.OnStopBoundEvent.AddListener(HandleStopBound);
        }

        protected virtual void OnDestroy()
        {
            _healthModule.OnDeadEvent.RemoveListener(HandleDeathEvent);
            _healthModule.OnHitEvent.RemoveListener(HandleHitEvent);
            _movement.OnStopBoundEvent.RemoveListener(HandleStopBound);
        }

        public Vector3 GetTargetPos(Entity targetEntity, float distance)
        {
            Vector3 targetPos = targetEntity.transform.position;
            float offset = distance + (targetEntity.CombatData.size / 2);
            targetPos.x += targetPos.x < transform.position.x ? offset : -offset;
            return targetPos;
        }

        public virtual bool TakeDamage(IDamageContext context)
        {
            return _healthModule?.TakeDamage(context) ?? false;
        }

        protected virtual void HandleHitEvent(IDamageContext context, int finalDamage)
        {
            OnHitEvent?.Invoke(finalDamage);
        }

        protected virtual void HandleDeathEvent(IDamageContext _)
        {
            if (IsDead) return;
            IsDead = true;

            StatusCompo?.ClearStatus();
            OnDeadEvent?.Invoke(this);
        }

        protected abstract void HandleStopBound();

        public void SetCombatData(EntityCombatDataSO combatData) => CombatData = combatData;

        public virtual void KnockBack(KnockBackDataSO knockBackData, float xDirection, float knockbackMultiplier)
        {
            if (!CheckCanKnockback(knockBackData, knockbackMultiplier)) return;

            Vector3 velocity = knockBackData.CalculateKnockback(xDirection, knockbackMultiplier);

            _movement.Knockback(velocity, knockBackData.useAirBone, knockBackData.canKnockbackStatic);
        }
        
        public abstract bool CheckIsAirborne();
        public virtual bool CheckCanKnockback(KnockBackDataSO knockBackData, float knockbackMultiplier) 
            => CanKnockback && knockBackData != null && !Mathf.Approximately(knockbackMultiplier, 0f);
        
        public abstract SoulType GetSoulType();

        public virtual void ApplyStatus(StatusPayLoad payLoad)
        {
            if (IsDead) return;
            
            StatusCompo?.ApplyStatus(payLoad);
        }
        
        public virtual void RemoveStatus(StatusType type) => StatusCompo?.RemoveStatus(type);

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (CombatData == null) return;

            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + Vector3.up * 0.5f, new Vector3(CombatData.size, 0.5f, 0.2f));
        }
#endif
    }
}
