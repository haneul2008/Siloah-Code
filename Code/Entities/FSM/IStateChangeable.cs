namespace Code.Entities.FSM
{
    public interface IStateChangeable
    {
        public StateChangeCondition Condition { get; }
        public StateDataSO StateData { get; }
        public bool IsPreInput { get; }
    }
}