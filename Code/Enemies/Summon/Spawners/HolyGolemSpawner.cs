using DependencyInjection.Runtime;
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
    public class HolyGolemSpawner : EnemySpawnSummon
    {
        [Inject] private EnemyManager _enemyManager;

        [SerializeField] private GameEventChannelSO feedbackChannel;
        [SerializeField] private GameEventChannelSO combatChannel;
        
        private HolyGolemEnemySpawnSummonDataSo _holyGolemEnemySpawnSummonData;
        public override void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            base.SetEnemySummon(enemy, damageModule, damageStat, summonData);
            _holyGolemEnemySpawnSummonData = summonData as HolyGolemEnemySpawnSummonDataSo; 
            
            Debug.Assert(_holyGolemEnemySpawnSummonData != null, "summonSpawnerData != null");
            
            EnemySpawn();
        }

        private void EnemySpawn()
        {
            EnemySpawnData spawnData = EnemySpawnSummonData.enemySpawn;
            spawnData.spawnPos = transform.position + EnemySpawnSummonData.enemyPosition;
            
            if (Physics.Raycast(spawnData.spawnPos + Vector3.up * 0.5f, Vector3.down,
                    out RaycastHit floor, 50f, LayerMask.GetMask("Ground"), QueryTriggerInteraction.Ignore))
            {
                spawnData.spawnPos = floor.point;
                if (spawnData.spawnType == EnemySpawnType.GenerateWithOffset)
                    spawnData.spawnType = EnemySpawnType.Generate;
            }

            NormalEnemy enemy = _enemyManager.SpawnEnemy(spawnData);
                
            combatChannel.RaiseEvent(CombatEvents.AddEnemyBattlefieldEvent.Initializer(enemy));
                
            ApplyEffect();
                
            Release();
        }

        private void ApplyEffect()
        {
            if(_holyGolemEnemySpawnSummonData.effectPoolItem == null)
                return;
            
            var evt = FeedbackEvents.EffectFeedbackEvent.Initializer(
                _holyGolemEnemySpawnSummonData.effectPoolItem, transform.position + _holyGolemEnemySpawnSummonData.effectPosition, Quaternion.identity);
            feedbackChannel.RaiseEvent(evt);
        }

        private void PlaySound()
        {
            if (_holyGolemEnemySpawnSummonData.soundId.IsValid())
                BroAudio.Play(_holyGolemEnemySpawnSummonData.soundId);
        }
    }
}
