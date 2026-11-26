using Ami.BroAudio;
using Code.Combat;
using Code.Contexts.Summons;
using Code.Enemies.Core.Attack.AttackerData;
using Code.Enemies.Summon;
using Code.Entities.Modules;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Core.Attack.Attacker
{
    public class SummonAttacker : AbstractAttacker
    {
        private SummonAttackerDataSO _summonAttackerData;
        private EntityRenderer _renderer;

        public override void Initialize(DamageModule damageModule, Enemy enemy, StatSO damageStat, GameEventChannelSO feedbackChannel)
        {
            base.Initialize(damageModule, enemy, damageStat, feedbackChannel);
            _renderer = enemy.GetModule<EntityRenderer>();
        }

        public override void SetupAttacker(AbstractAttackerDataSO attackerData)
        {
            base.SetupAttacker(attackerData);
            _summonAttackerData = attackerData as SummonAttackerDataSO;
            
            Debug.Assert(_summonAttackerData != null, "AttackerData is not CastAttackerData");
        }

        public override void AttackTriggered()
        {
            Vector3 offset = _summonAttackerData.summonPosition;
            offset.x = _renderer.IsFacingRight ? offset.x : -offset.x;
            
            Vector3 summonPos = _enemy.transform.position + offset;
            
            EnemySummon summon = PoolManagerMono.Instance.Pop<EnemySummon>(_summonAttackerData.summonItem);
            SummonContext context = new SummonContext(_enemy, summonPos, Vector3.zero);
            summon.SetUp(context);
            summon.SetEnemySummon(_enemy, _damageModule, _damageStat,  _summonAttackerData.summonData);

            PlaySummonEffect(summonPos);
            
            if (_summonAttackerData.soundId.IsValid())
                BroAudio.Play(_summonAttackerData.soundId); 

            Impulse();
        }

        private void PlaySummonEffect(Vector3 summonPos)
        {
            if (_summonAttackerData.effectPoolItem == null)
                return;

            Vector3 effectOffset = _summonAttackerData.effectPosition;
            effectOffset.x = _renderer.IsFacingRight ? effectOffset.x : -effectOffset.x;

            Quaternion effectRotation = _renderer.IsFacingRight
                ? Quaternion.identity
                : Quaternion.Euler(0, 180, 0);

            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                _summonAttackerData.effectPoolItem,
                summonPos + effectOffset,
                effectRotation);
            _feedbackChannel.RaiseEvent(evt);
        }
        
        private void Impulse()
        {
            var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(_summonAttackerData.impulseData);
            _feedbackChannel.RaiseEvent(evt);
        }

        public override void StartAttack()
        {
        }

        public override void EndAttack()
        {
            
        }
    }
}
