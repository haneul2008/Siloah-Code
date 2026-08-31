using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Code.Utility.PreBuilds.Editor
{
    public class AutoPreBuilder : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;
        public void OnPreprocessBuild(BuildReport report)
        {
            Debug.Log("빌드 프로세스 가동 시작!");
            PreBuildManager.RunPipeline();
        }
    }
}