using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Code.Battlefield;
using Code.Combat;
using Code.Stages;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Code.Cheats.Editor
{
    public sealed class CheatBattlefieldCatalogBuilder : IPreprocessBuildWithReport
    {
        private const string AssetPath = "Assets/Code/Cheats/Resources/Cheats/CheatBattlefieldCatalog.asset";

        public int callbackOrder => 0;

        [InitializeOnLoadMethod]
        private static void BuildMissingCatalogOnLoad()
        {
            EditorApplication.delayCall += () =>
            {
                if (AssetDatabase.LoadAssetAtPath<CheatBattlefieldCatalogSO>(AssetPath) == null)
                    Rebuild();
            };
        }

        [MenuItem("Tools/Cheats/Refresh Battlefield Catalog")]
        public static void Rebuild()
        {
            var references = AssetDatabase.LoadAssetAtPath<CheatReferencesSO>(
                "Assets/Code/Cheats/Resources/Cheats/CheatReferences.asset");
            if (references == null || references.StageManager == null)
                throw new InvalidOperationException("CheatReferences has no StageActiveManagerSO.");

            var stageList = new SerializedObject(references.StageManager).FindProperty("stageDataList");
            if (stageList == null)
                throw new InvalidOperationException("StageActiveManagerSO stageDataList was not found.");

            var scenePaths = EditorBuildSettings.scenes.Where(scene => scene.enabled)
                .ToDictionary(scene => Path.GetFileNameWithoutExtension(scene.path), scene => scene.path);
            var groups = new List<CheatStageBattlefields>();
            int battlefieldCount = 0;

            for (int index = 0; index < stageList.arraySize; index++)
            {
                var stage = stageList.GetArrayElementAtIndex(index).objectReferenceValue as StageDataSO;
                if (stage == null || !stage.isStage) continue;

                var group = new CheatStageBattlefields { stage = stage };
                if (scenePaths.TryGetValue(stage.sceneName.ToString(), out string scenePath))
                {
                    var scene = EditorSceneManager.OpenPreviewScene(scenePath);
                    try
                    {
                        foreach (var root in scene.GetRootGameObjects())
                        foreach (var trigger in root.GetComponentsInChildren<CombatTrigger>(true))
                        {
                            var data = new SerializedObject(trigger).FindProperty("battlefieldData")
                                ?.objectReferenceValue as BattlefieldDataSO;
                            if (data == null) continue;

                            group.battlefields.Add(new CheatBattlefieldEntry
                            {
                                battlefield = data,
                                triggerParentName = trigger.transform.parent != null
                                    ? trigger.transform.parent.name : trigger.name
                            });
                            battlefieldCount++;
                        }
                    }
                    finally
                    {
                        EditorSceneManager.ClosePreviewScene(scene);
                    }
                }

                groups.Add(group);
            }

            var catalog = AssetDatabase.LoadAssetAtPath<CheatBattlefieldCatalogSO>(AssetPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<CheatBattlefieldCatalogSO>();
                AssetDatabase.CreateAsset(catalog, AssetPath);
            }
            catalog.stages = groups;
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[CheatEditor] Battlefield catalog refreshed: {groups.Count} stages, {battlefieldCount} triggers.");
        }

        public void OnPreprocessBuild(BuildReport report) => Rebuild();
    }
}
