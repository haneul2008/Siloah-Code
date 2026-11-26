using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Summons;
using Code.Enemies.Core;
using Code.Entities.StatSystem;
using Code.Summons.Base;
using UnityEngine;

namespace Code.Enemies.Summon
{
    public abstract class EnemySummon : PoolingSummon<SummonContext>, IAttackable
    {
        protected EnemySummonDataSO _summonData;
        protected DamageModule _damageModule;
        protected StatSO _damageStat;
        protected Enemy _enemy;
        
        public Transform AttackerTrm => transform;

        public virtual void SetEnemySummon(Enemy enemy, DamageModule damageModule, StatSO damageStat, EnemySummonDataSO summonData)
        {
            _damageModule = damageModule;
            _summonData =  summonData;
            _damageStat = damageStat;
            _enemy = enemy;
        }
    }
}