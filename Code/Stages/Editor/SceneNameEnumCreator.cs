using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Code.Stages.Editor
{
    public class SceneNameEnumCreator
    {
        
        [InitializeOnLoadMethod]
        public static void RegisterSceneListChangedCallback()
        {
            EditorBuildSettings.sceneListChanged -= CreateEnum;
            EditorBuildSettings.sceneListChanged += CreateEnum;
        }
        [MenuItem("Tools/Create scene enum file")]
        public static void CreateEnum()
        {
            string filpName = "SceneName.cs";
            string filpPath = "Assets/Code/Stages/Enum/";
            
            
            EditorBuildSettingsScene[] sceneList = EditorBuildSettings.scenes;

            if (sceneList.Length == 0) 
                return;

            if (Directory.Exists(filpPath) == false)
            {
                Directory.CreateDirectory(filpPath);
            }
            
            List<string> sceneNameList = new List<string>();
            
            foreach (var scene in sceneList)
            {
                string[] paths = scene.path.Split('/');
                sceneNameList.Add(paths[^1].Split('.')[0]);
            }

            StreamWriter sw = new StreamWriter($"{filpPath}/{filpName}");
            
// =================== Header 부분 ===================
            string header = $@"
// SceneNameEnumCreator.cs가 자동 생성한 SceneName.cs 입니다.
namespace Code.Stages.Enum
{{
    public enum SceneNameEnum
    {{";

// =================== 실제 Enum 값이 될 부분 ===================
            sw.WriteLine(header);
            foreach (var sceneName in sceneNameList)
            {
                sw.WriteLine($"\t\t{sceneName},");
            }
            
// =================== Footer 부분 ===================
            string footer = $@"
	}}
}}";
            sw.WriteLine(footer);
            sw.Close();
            
            AssetDatabase.Refresh();
            Debug.Log($"{filpName} 파일 생성 성공! ( 경로 : {filpPath} )");
        }
    }
}