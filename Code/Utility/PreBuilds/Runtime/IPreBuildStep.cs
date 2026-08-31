namespace Code.Utility.PreBuilds.Runtime
{
    public interface IPreBuildStep
    {
        int ExecutionOrder { get; }
        string StepName { get; }
        bool Execute();
    }
}