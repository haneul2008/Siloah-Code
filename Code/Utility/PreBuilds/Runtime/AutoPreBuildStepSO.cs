using UnityEngine;

namespace Code.Utility.PreBuilds.Runtime
{
    public abstract class AutoPreBuildStepSO : ScriptableObject, IPreBuildStep
    {
        public abstract int ExecutionOrder { get; protected set; }
        public abstract string StepName { get; protected set; }
        public abstract bool Execute();
    }
}