namespace EventSystem
{
    public static class SaveDataEvents
    {
        public static readonly GameSaveDataEvent GameSaveDataEvent = new GameSaveDataEvent();
        public static readonly GameLoadDataEvent GameLoadDataEvent = new GameLoadDataEvent();
    }

    public class GameSaveDataEvent : GameEvent
    { }
    
    public class GameLoadDataEvent : GameEvent
    { }
}