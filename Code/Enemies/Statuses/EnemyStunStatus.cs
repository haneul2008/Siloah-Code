using DependencyInjection.Runtime;
using Code.Effects;
using Code.Enemies.Core;
using Code.Entities.Modules;
using Code.Modules;
using Code.Statuses;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Statuses
{
    public class EnemyStunStatus : Status
    {
        [Inject] private PoolManagerMono _poolManager;

        [SerializeField] private PoolItemSO effectItem; //나중에 SO로 분리
        
        private Enemy _enemy;
        private EntityMovement _movement;
        private PoolingEffect _currentEffect;
        
        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);
            
            _enemy = owner as Enemy;
            _movement = owner.GetModule<EntityMovement>();
        }

        public override void Apply(StatusPayLoad payLoad)
        {
            base.Apply(payLoad);
            
            _movement.SetCanManualMove(false);
            _enemy.StateChannel.SendEventMessage(EnemyStateEnum.STATUS);
            
            if(_currentEffect is not null) return;
            
            _currentEffect = _poolManager.Pop<PoolingEffect>(effectItem);
            _currentEffect.PlayVFX(_owner.transform.position, Quaternion.identity, _owner.transform);
            _currentEffect.SetDuration(payLoad.duration);
        }

        public override void End()
        {
            base.End();

            var stateVar = _enemy.GetBlackboardVariable<EnemyStateEnum>("CurrentState");
            EnemyStateEnum currentState = stateVar?.Value ?? EnemyStateEnum.STATUS;

            // Do not let a stun timer overwrite the physical airborne/recovery flow.
            // EntityMovement will restore manual movement when the airborne knockback ends,
            // and the wake-up behavior owns the temporary Ghost layer.
            if (_movement.IsAirborneKnockbackActive == false
                && currentState != EnemyStateEnum.AIRBONE
                && currentState != EnemyStateEnum.WAKEUP)
            {
                _movement.SetCanManualMove(true);
                _enemy.StateChannel.SendEventMessage(EnemyStateEnum.WANDERING);
            }

            _currentEffect?.StopPoolEffect();
            _currentEffect = null;
        }
    }
}
