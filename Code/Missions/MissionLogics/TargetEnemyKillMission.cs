using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Enemies.Core;
using Code.Entities;
using Code.Utility;
using EventSystem;
using UnityEngine;

namespace Code.Missions.MissionLogics
{
    [Serializable]
    public class TargetEnemyKillMission : MissionLogic
    {
        [SerializeField, TypeSelector(typeof(IAttackSource))] private string targetSource;
        [SerializeField] private EnemyDataSO targetEnemy; //null일 경우 모든 적 타겟
        [SerializeField] private GameEventChannelSO combatChannel;
        [SerializeField] private int targetKill;
        
        private Type _sourceType;
        private int _currentKill;
        
        public override void StartMission()
        {
            combatChannel.AddListener<StartBattlefieldEvent>(HandleBattlefieldStart);
            combatChannel.AddListener<AddEnemyBattlefieldEvent>(HandleEnemyAdd);

            _sourceType = Type.GetType(targetSource);
        }

        public override void Release()
        {
            base.Release();
            
            combatChannel.RemoveListener<StartBattlefieldEvent>(HandleBattlefieldStart);
            combatChannel.RemoveListener<AddEnemyBattlefieldEvent>(HandleEnemyAdd);
        }

        private void HandleEnemyAdd(AddEnemyBattlefieldEvent evt) => SubscribeEnemyDeadEvent(evt.enemy);

        private void HandleBattlefieldStart(StartBattlefieldEvent evt)
        {
            foreach (Enemy enemy in evt.spawnEnemies)
                SubscribeEnemyDeadEvent(enemy);
        }

        private void SubscribeEnemyDeadEvent(Enemy enemy)
        {
            EnemyDataSO enemyData = enemy.EnemyData;
                
            if (targetEnemy != null && enemyData != targetEnemy) return;
                
            HealthModule health = enemy.GetModule<HealthModule>();
            
            enemy.OnDeadEvent.AddListener(HandleTargetDead); //이 부분은 수정 필요할 듯
            health.OnDeadEvent.AddListener(HandleHealthDead);
        }

        private void HandleTargetDead(Entity target)
        {
            HealthModule health = target.GetModule<HealthModule>();
            
            target.OnDeadEvent.RemoveListener(HandleTargetDead);
            health.OnDeadEvent.RemoveListener(HandleHealthDead);
        }

        private void HandleHealthDead(IDamageContext dmgContext)
        {
            if(dmgContext?.Source == null || ContainsSource(dmgContext.Source, _sourceType) == false) return;
            
            _currentKill++;
            
            ChangeProgress();
            
            if(_currentKill == targetKill)
                ChangeState(MissionState.Success);
        }

        private bool ContainsSource(IAttackSource startSource, Type sourceType)
        {
            IAttackSource currentSource = startSource;
            
            while (currentSource != null)
            {
                if(currentSource.GetType() == sourceType) return true;
                currentSource = currentSource.Source;
            }
            
            return false;
        }

        public override bool TryComplete() => _currentKill >= targetKill;

        public override string BindObjectiveDesc(string baseDesc) => string.Format(baseDesc, targetKill);

        public override string BindProgress(string baseDesc) => string.Format(baseDesc, _currentKill, targetKill);
    }
}