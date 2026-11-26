using System.Collections.Generic;
using Code.Battlefield;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Enemies.Core;
using Code.Enemies.Core.NormalEnemies;
using EventSystem;

namespace EventSystem
{
    public static class CombatEvents
    {
        public static readonly CombatStartEvent CombatStartEvent = new CombatStartEvent();
        public static readonly CombatEndEvent CombatEndEvent = new CombatEndEvent();
        public static readonly StartBattlefieldEvent StartBattlefieldEvent = new StartBattlefieldEvent();
        public static readonly AddEnemyBattlefieldEvent AddEnemyBattlefieldEvent = new AddEnemyBattlefieldEvent();
        public static readonly AttackSuccessEvent AttackSuccessEvent = new AttackSuccessEvent();
    }

    public class CombatStartEvent : GameEvent
    {
    }
    
    public class CombatEndEvent : GameEvent
    {
    }
    
    public class AddEnemyBattlefieldEvent : GameEvent
    {
        public NormalEnemy enemy;
        public AddEnemyBattlefieldEvent Initializer(NormalEnemy enemy)
        {
            this.enemy = enemy;
            return this;
        }
    }

    public class StartBattlefieldEvent : GameEvent
    {
        public BattlefieldDataSO currentFieldData;
        public IReadOnlyList<Enemy> spawnEnemies;

        public StartBattlefieldEvent Initializer(BattlefieldDataSO fieldData, IReadOnlyList<Enemy> enemies)
        {
            currentFieldData = fieldData;
            spawnEnemies = enemies;
            return this;
        }
    }

    public class AttackSuccessEvent : GameEvent
    {
        public AttackSuccessEvent Initializer(IDamageContext dmgContext, HashSet<IDamageable> damageables)
        {
            this.dmgContext = dmgContext;
            this.damageables = damageables;
            return this;
        }
        
        public IDamageContext dmgContext;
        public HashSet<IDamageable> damageables;
    }
}