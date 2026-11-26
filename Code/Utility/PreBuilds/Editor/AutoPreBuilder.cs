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
            if (!PreBuildManager.RunPipeline())
            {
                throw new BuildFailedException("빌드 사전 작업 검증에 실패했습니다. Console의 오류를 확인해주세요.");
            }
        }
    }
}
