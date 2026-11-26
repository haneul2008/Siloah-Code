using Code.Utility.PreBuilds.Runtime;
using GondrLib.ObjectPool.RunTime;
using UnityEditor;
using UnityEngine;

namespace Code.Utility.PreBuilds.Editor
{
    public class PoolItemValidationBuildStep : IPreBuildStep
    {
        // 다른 단계에서 에셋을 변경하기 전에 참조부터 검사한다.
        public int ExecutionOrder => int.MinValue;
        public string StepName => "PoolItem 프리팹 검증";

        public bool Execute()
        {
            string[] guids = AssetDatabase.FindAssets("t:PoolItemSO");
            int invalidCount = 0;

            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                PoolItemSO item = AssetDatabase.LoadAssetAtPath<PoolItemSO>(path);
                string error = GetValidationError(item);
                if (error == null) continue;

                invalidCount++;
                Debug.LogError($"[PoolItem 검증 실패] {path}\n{error}", item);
            }

            if (invalidCount > 0)
            {
                Debug.LogError($"[PoolItem 검증] 총 {guids.Length}개 중 {invalidCount}개에 문제가 있습니다.");
                return false;
            }

            Debug.Log($"[PoolItem 검증] {guids.Length}개 프리팹 참조가 정상입니다.");
            return true;
        }

        private static string GetValidationError(PoolItemSO item)
        {
            if (item == null)
                return "PoolItem 에셋을 불러올 수 없습니다.";

            GameObject prefab = item.prefab;
            if (prefab == null)
                return "prefab이 비어 있거나 참조가 유실되었습니다.";

            if (!PrefabUtility.IsPartOfPrefabAsset(prefab) || prefab.transform.parent != null)
                return $"'{prefab.name}'은 프리팹 에셋의 루트 오브젝트가 아닙니다.";

            // PoolManagerSO.InitializePool과 동일하게 루트에서 검색한다.
            IPoolable poolable = prefab.GetComponent<IPoolable>();
            if (poolable == null)
                return $"프리팹 '{prefab.name}'의 루트에 IPoolable 컴포넌트가 없습니다.";

            if (poolable.PoolItem != item)
            {
                string linkedItem = poolable.PoolItem != null ? poolable.PoolItem.name : "None (Missing)";
                return $"프리팹 '{prefab.name}'의 PoolItem이 현재 에셋을 가리키지 않습니다. " +
                       $"현재: {linkedItem}, 기대: {item.name}";
            }

            return null;
        }
    }
}
