using Code.Enemies.Core.BossSystem;
using Code.Enemies.Core.BossSystem.Bosses;

namespace EventSystem
{
    public static class BossEvents
    {
        public static readonly CrystalInteractEvent CrystalInteractEvent = new CrystalInteractEvent();
        public static readonly CrystalOffEvent CrystalOffEvent = new CrystalOffEvent();
        public static readonly BossStageStartEvent BossStageStartEvent = new BossStageStartEvent();
        public static readonly BossCutSceneEndEvent BossCutSceneEndEvent = new BossCutSceneEndEvent();
        public static readonly BossStageEndEvent BossStageEndEvent = new BossStageEndEvent();
        public static readonly BossActiveEvent BossActiveEvent = new BossActiveEvent();
    }

    public class CrystalInteractEvent : GameEvent
    {
        public JewelerBoss jeweler;
        
        public CrystalInteractEvent Initializer(JewelerBoss jeweler)
        {
            this.jeweler = jeweler;
            return this;
        }
    }
    
    public class CrystalOffEvent : GameEvent
    {
    }
    
    public class BossStageStartEvent : GameEvent
    {
        public Boss boss;
        
        public BossStageStartEvent Initializer(Boss boss)
        {
            this.boss = boss;
            return this;
        }
    }
    
    public class BossStageEndEvent : GameEvent
    {
    }

    public class BossCutSceneEndEvent : GameEvent
    {
    }

    public class BossActiveEvent : GameEvent
    {
        public Boss boss;

        public BossActiveEvent Initializer(Boss boss)
        {
            this.boss = boss;
            return this;
        }
    }
}