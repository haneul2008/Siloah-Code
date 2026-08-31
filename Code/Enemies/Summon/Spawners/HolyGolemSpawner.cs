using System;
using Ami.BroAudio;
using Code.Combat;
using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using Code.Enemies.Core.Spawner;
using Code.Entities.StatSystem;
using EventSystem;
using UnityEngine;

namespace Code.Enemies.Summon.Spawners
{
    public class HolyGolemSpawner : SpawnSummon
    {
        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private GameEventChannelSO combatChannel;
        
        private HolyGolemSpawnSummonDataSO holyGolemSpawnSummonData;
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            holyGolemSpawnSummonData = summonData as HolyGolemSpawnSummonDataSO; 
            
            Debug.Assert(holyGolemSpawnSummonData != null, "summonSpawnerData != null");
            
            EnemySpawn();
        }

        private void EnemySpawn()
        {
            EnemySpawnData spawnData = spawnSummonData.enemySpawn;
            spawnData.spawnPos = transform.position + spawnSummonData.enemyPosition;

            NormalEnemy enemy = EnemyManager.Instance.SpawnEnemy(spawnData);
                
            combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
                
            ApplyEffect();
                
            Release();
        }

        private void ApplyEffect()
        {
            if(holyGolemSpawnSummonData.effectPoolItem == null)
                return;
            
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                holyGolemSpawnSummonData.effectPoolItem, transform.position + holyGolemSpawnSummonData.effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }

        private void PlaySound()
        {
            if (holyGolemSpawnSummonData.soundId.IsValid())
                BroAudio.Play(holyGolemSpawnSummonData.soundId);
        }
    }
}
