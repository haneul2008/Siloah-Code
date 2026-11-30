using DependencyInjection.Runtime;
using Code.Combat;
using Code.Effects;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Entities.StatSystem;
using Code.Utility;
using EventSystem;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Core.Attack.Attacker
{
    public abstract class AbstractAttacker : MonoBehaviour
    {
        [Inject] protected PoolManagerMono _poolManager;

        [field: SerializeField] public AttackerType AttackerType { get; private set; }

        public AbstractAttackerDataSO PrevAttackerData { get; private set; }

        protected GameEventChannelSO _feedbackChannel;
        protected DamageModule _damageModule;
        protected StatSO _damageStat;
        protected Enemy _enemy;

        public virtual void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            _enemy = enemy;
            _damageStat = damageStat;
            _damageModule = damageModule;
            _feedbackChannel = feedbackChannel;
        }

        public virtual void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            PrevAttackerData = attackerData;
        }

        public abstract void StartAttack();
        public abstract void AttackTriggered();
        public abstract void EndAttack();

        protected void PlayEffect(AbstractAttackerDataSO attackerData)
        {
            if (attackerData.effectPoolItem is null) return;

            PoolingEffect effect = _poolManager.Pop<PoolingEffect>(attackerData.effectPoolItem);

            float xDir = EntityUtility.GetFacingDirection(_enemy).x;
            Vector3 offset = attackerData.effectPosition;
            offset.x *= xDir;

            Vector3 effectPos = _enemy.transform.position + offset;

            effect.PlayVFX(effectPos, Quaternion.identity);
        }

        protected void Impulse(AbstractAttackerDataSO attackerData)
        {
            if (attackerData.impulseData is null) return;

            _feedbackChannel.RaiseEvent(FeedbackEvents.ImpulseFeedbackEvent.Initializer(attackerData.impulseData));
        }
    }
}