using Ami.BroAudio;
using Code.Combat;
using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Jewels
{
    public class GreenJewel : Jewel
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private GameEventChannelSO combatChannel;
        
        private GreenJewelSummonDataSO _greenJewelData;
        
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            
            if (_greenJewelData == null)
                _greenJewelData = summonData as GreenJewelSummonDataSO;
            
            Debug.Assert(_greenJewelData != null, "_greenJewelData != null");

            Attack();
        }
        
        protected override async void Attack()
        {
            base.Attack();
            Vector3 pos = _greenJewelData.centerPos + new Vector3(
                Random.Range(-_greenJewelData.landingOffset, _greenJewelData.landingOffset), 0, 
                Random.Range(-_greenJewelData.landingOffset, _greenJewelData.landingOffset));
            pos.y = _greenJewelData.yPos;
            
            await ThrowTo(pos);
            
            Explosion();
            
            await Awaitable.WaitForSecondsAsync(ReleaseDuration);
            Release();
        }

        private void Explosion()
        {
            EnemySpawnData spawnData = new EnemySpawnData
            {
                enemyData = _greenJewelData.jewelEnemyData,
                spawnPos = transform.position,
                spawnType = EnemySpawnType.Create
            };
            NormalEnemy enemy = EnemyManager.Instance.SpawnEnemy(spawnData);
            combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
            
            if (_greenJewelData.soundId.IsValid())
                BroAudio.Play(_greenJewelData.soundId);
            
            Impulse();

            ApplyEffect();
        }

        private void ApplyEffect()
        {
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                _greenJewelData.effectPoolItem, transform.position + _greenJewelData.effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }

        private void Impulse()
        {
            var evt = FeedbackEvents.ImpulseFeedbackEvent.Initializer(_greenJewelData.impulseData);
            feedbackChannel.RaiseEvent(evt);
        }
    }
}
