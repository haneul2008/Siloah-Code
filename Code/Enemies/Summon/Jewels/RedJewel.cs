using Ami.BroAudio;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Detectors;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    public class RedJewel : Jewel
    {
        [SerializeField] private DamageCaster damageCaster;
        [SerializeField] private GameEventChannelSO feedbackChannel;

        private RedJewelSummonDataSO _redJewelData;
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            
            if (_redJewelData == null)
                _redJewelData = summonData as RedJewelSummonDataSO;
            
            Debug.Assert(_redJewelData != null, "_redJewelData != null");

            damageCaster.StartCasting();
            Attack();
        }

        protected override async void Attack()
        {
            base.Attack();
            Vector3 pos = _enemy.PlayerFinder.Target.transform.position + new Vector3(
                Random.Range(-_redJewelData.landingOffset, _redJewelData.landingOffset), 0, 
                Random.Range(-_redJewelData.landingOffset, _redJewelData.landingOffset));
            pos.y = _redJewelData.yPos;
            
            await ThrowTo(pos);
            
            Explosion();
            
            await Awaitable.WaitForSecondsAsync(ReleaseDuration);
            Release();
        }

        private void Explosion()
        {
            DamageContext damageContext = _damageModule.GetDamageContext(
                _damageStat, _redJewelData.attackData, _enemy, this,  out var isCritical);
            damageCaster.CastDamage(_redJewelData.detectorData, damageContext, out _);
            
            if (_redJewelData.soundId.IsValid())
                BroAudio.Play(_redJewelData.soundId);
            
            Impulse();

            ApplyEffect();
        }

        private void ApplyEffect()
        {
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                _redJewelData.effectPoolItem, transform.position + _redJewelData.effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }

        private void Impulse()
        {
            var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(_redJewelData.impulseData);
            feedbackChannel.RaiseEvent(evt);
        }
    }
}