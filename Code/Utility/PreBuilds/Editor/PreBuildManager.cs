using System;
using System.Collections.Generic;
using System.Linq;
using Code.Utility.PreBuilds.Runtime;
using UnityEditor;
using UnityEngine;

namespace Code.Utility.PreBuilds.Editor
{
    public class PreBuildManager : EditorWindow
    {
        [MenuItem("Tools/PreBuild Manager")]
        public static void ShowWindow()
        {
            GetWindow<PreBuildManager>("PreBuild Manager");
        }

        private void OnGUI()
        {
            GUILayout.Space(15);
            if (GUILayout.Button("빌드 전 세팅 일괄 실행", GUILayout.Height(40)))
            {
                RunPipeline();
            }
        }

        public static bool RunPipeline()
        {
            var allSteps = new List<IPreBuildStep>();
            
            var allDerivedTypes = TypeCache.GetTypesDerivedFrom<IPreBuildStep>();

            foreach (var type in allDerivedTypes)
            {
                // 추상 클래스나 인터페이스 자체는 건너뜀
                if (type.IsAbstract || type.IsInterface) continue;
                
                if (typeof(ScriptableObject).IsAssignableFrom(type))
                {
                    string[] guids = AssetDatabase.FindAssets($"t:{type.Name}");
                
                    foreach (string guid in guids)
                    {
                        string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                        var soInstance = AssetDatabase.LoadAssetAtPath(assetPath, type) as IPreBuildStep;
                    
                        if (soInstance != null)
                        {
                            allSteps.Add(soInstance);
                        }
                    }
                }
                else
                    allSteps.Add((IPreBuildStep)Activator.CreateInstance(type));
            }
            
            var orderedSteps = allSteps.OrderBy(s => s.ExecutionOrder).ToList();

            Debug.Log("<b>[빌드 사전 작업 파이프라인 가동]</b>");

            // 3. 순서대로 실행
            foreach (var step in orderedSteps)
            {
                Debug.Log($"▶ 실행 중: {step.StepName} (순위: {step.ExecutionOrder})");
            
                bool isSuccess = step.Execute();
            
                if (!isSuccess)
                {
                    Debug.LogError($"<b>[파이프라인 중단]</b> '{step.StepName}' 단계에서 에러가 발생해 세팅을 멈춥니다.");
                    return false; // 하나라도 실패하면 뒤쪽 세팅과 빌드를 중단
                }
            }

            Debug.Log("<b>모든 빌드 사전 세팅이 완벽하게 끝났습니다!</b>");
            return true;
        }
    }
}
