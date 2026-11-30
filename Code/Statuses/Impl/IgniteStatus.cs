using DependencyInjection.Runtime;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Effects;
using Code.Entities.StatSystem;
using Code.Modules;
using EventSystem;
using UnityEngine;
using UnityEngine.Events;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Statuses.Impl
{
    public class IgniteStatus : Status
    {
        [Inject] private PoolManagerMono _poolManager;

        public UnityEvent OnExplosionEvent;
        
        [SerializeField] private Transform gaugeTrm;
        [SerializeField] private StatSO igniteHitCountStat;
        
        private IDamageable _damageableOwner;
        private IgniteStatusDataSO _castedData;
        private HealthModule _health;
        
        private int _currentHit;
        private bool _isActive;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            _damageableOwner = owner as IDamageable;
            Debug.Assert(_damageableOwner != null, $"Owner is not damageable : {owner}");
            
            _health = owner.GetModule<HealthModule>();
            _castedData = StatusData as IgniteStatusDataSO;

            _health.OnHitEvent.RemoveListener(HandleOwnerHit);
            _health.OnHitEvent.AddListener(HandleOwnerHit);
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);
            
            _timer = _castedData.duration;
            _currentHit = 0;
            _isActive = true;
            
            InvokeGaugeNotifyEvent();
        }

        public override void Refresh(StatusPayLoad payLoad)
        {
            _timer = _castedData.duration;
        }

        public override void End()
        {
            base.End();

            _isActive = false;
            _currentHit = 0;

            InvokeGaugeHideEvent();
        }

        private void HandleOwnerHit(IDamageContext context, int finalDamage)
        {
            if (!_isActive || context == null) return;
            if(context.AttackData == _castedData.attackData) return;

            int hitCount = 1;
            if (context.Source is ModuleOwner targetOwner 
                && targetOwner.GetModule<EntityStatCompo>() is EntityStatCompo statCompo
                && statCompo.TryGetStat(igniteHitCountStat, out StatSO stat))
            {
                hitCount = Mathf.RoundToInt(stat.Value);
            }

            _currentHit += hitCount;
            InvokeGaugeNotifyEvent();

            if (_currentHit >= _castedData.targetHit)
            {
                _isActive = false;
                TakeDamage(context, _damageableOwner);
                PlayEffect();

                InvokeGaugeHideEvent();
                InvokeStatusEnd(_castedData.statusType);
                
                OnExplosionEvent?.Invoke();
            }
        }

        private void OnDestroy()
        {
            if (_health != null)
                _health.OnHitEvent.RemoveListener(HandleOwnerHit);
        }

        private void TakeDamage(IDamageContext context, IDamageable damageable)
        {
            if(context.Attacker is ModuleOwner moduleOwner == false) return;
            
            DamageModule attackerDamageModule = moduleOwner.GetModule<DamageModule>();
            DamageContext newContext = attackerDamageModule.GetDamageContext(_castedData.majorStat,
                _castedData.attackData, context.Source, context.Attacker, out _, color: _castedData.signatureColor);
            
            damageable.TakeDamage(newContext);
        }

        private void PlayEffect()
        {
            PoolingEffect effect = _poolManager.Pop<PoolingEffect>(_castedData.explosionItem);
            effect.PlayVFX(_owner.transform.position, Quaternion.identity, _owner.transform);
        }

        private void InvokeGaugeNotifyEvent()
        {
            BurnGaugeEvent evt = StatusEvents.BurnGaugeEvent.Initializer(_currentHit, _castedData.targetHit, _owner, gaugeTrm);
            _castedData.statusChannel.RaiseEvent(evt);
        }

        private void InvokeGaugeHideEvent()
        {
            BurnGaugeHideEvent evt = StatusEvents.BurnGaugeHideEvent.Initializer(_owner);
            _castedData.statusChannel.RaiseEvent(evt);
        }
    }
}
