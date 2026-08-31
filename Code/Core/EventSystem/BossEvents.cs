using Code.Enemies.Core.BossSystem;

namespace EventSystem
{
    public static class BossEvents
    {
        public static readonly CrystalInteractEvent CrystalInteractEvent = new CrystalInteractEvent();
        public static readonly CrystalOffEvent CrystalOffEvent = new CrystalOffEvent();
        public static readonly BossStageStartEvent BossStageStartEvent = new BossStageStartEvent();
        public static readonly BossCutSceneEndEvent BossCutSceneEndEvent = new BossCutSceneEndEvent();
        public static readonly BossStageEndEvent BossStageEndEvent = new BossStageEndEvent();
    }

    public class CrystalInteractEvent : GameEvent
    {
        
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
}