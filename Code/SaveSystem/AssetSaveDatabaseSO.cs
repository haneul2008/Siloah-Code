using System.Collections.Generic;
using Code.Utility;
using UnityEditor;
using UnityEngine;

namespace Code.SaveSystem
{
    [CreateAssetMenu(fileName = "AssetSaveDatabase", menuName = "SO/SaveSystem/Database", order = 0)]
    public class AssetSaveDatabaseSO : ScriptableObject
    {
        public List<LoadableDataSO> saveDataList;

#if UNITY_EDITOR
        private bool _isRefreshQueued;

        private void OnEnable()
        {
            QueueDataRefresh();
        }

        private void OnValidate()
        {
            QueueDataRefresh();
        }

        private void OnDisable()
        {
            EditorApplication.delayCall -= RefreshDataWhenEditorIsReady;
            _isRefreshQueued = false;
        }

        [ContextMenu("Get all asset")]
        public void GetAllData()
        {
            if (EditorApplication.isUpdating || EditorApplication.isCompiling ||
                AssetDatabase.IsAssetImportWorkerProcess())
            {
                QueueDataRefresh();
                return;
            }

            List<LoadableDataSO> allData = EditorAssetsFinder.GetAllAssetsOfType<LoadableDataSO>();
            allData.Sort((left, right) => string.CompareOrdinal(
                AssetDatabase.GetAssetPath(left), AssetDatabase.GetAssetPath(right)));
            if (HasSameData(allData)) return;

            saveDataList = allData;
            EditorUtility.SetDirty(this);
        }
        
        private void QueueDataRefresh()
        {
            if (_isRefreshQueued || AssetDatabase.IsAssetImportWorkerProcess()) return;

            _isRefreshQueued = true;
            EditorApplication.delayCall += RefreshDataWhenEditorIsReady;
        }

        private void RefreshDataWhenEditorIsReady()
        {
            EditorApplication.delayCall -= RefreshDataWhenEditorIsReady;
            _isRefreshQueued = false;

            if (this == null) return;

            if (EditorApplication.isUpdating || EditorApplication.isCompiling)
            {
                QueueDataRefresh();
                return;
            }

            GetAllData();
        }

        private bool HasSameData(IReadOnlyList<LoadableDataSO> data)
        {
            if (saveDataList == null || saveDataList.Count != data.Count) return false;

            for (int i = 0; i < data.Count; i++)
            {
                if (saveDataList[i] != data[i]) return false;
            }

            return true;
        }
#endif
    }
}
