using Ami.BroAudio;
using Code.Combat;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;
using Work.Common.Core.GondrLib.ObjectPool.RunTime;

namespace Code.Enemies.Summon.Jewels
{
    public class PurpleJewel : Jewel
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private GameEventChannelSO bossChannel;
        
        private PurpleJewelSummonDataSO _purpleJewelData;
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            
            if (_purpleJewelData == null)
                _purpleJewelData = summonData as PurpleJewelSummonDataSO;
            
            Debug.Assert(_purpleJewelData != null, "_purpleJewelData != null");

            Attack();
        }

        protected async override void Attack()
        {
            base.Attack();
            Vector3 pos = _purpleJewelData.crystalSpawnPos;
            await ThrowTo(pos);
            _visual.enabled = false;
            decalShadow.gameObject.SetActive(false);
            
            bossChannel.RaiseEvent(BossEvents.CrystalInteractEvent.Initializer(_jeweler));
            
            if (_purpleJewelData.soundId.IsValid())
                BroAudio.Play(_purpleJewelData.soundId);
            
            Impulse();
            
            await Awaitable.WaitForSecondsAsync(ReleaseDuration);
            Release();
        }
        
        private void Impulse()
        {
            var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(_purpleJewelData.impulseData);
            feedbackChannel.RaiseEvent(evt);
        }
    }
}