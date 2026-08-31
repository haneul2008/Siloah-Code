using System.Collections.Generic;
using System.IO;
using System.Linq;
using EventSystem;
using UnityEngine;

namespace Code.SaveSystem
{
    [DefaultExecutionOrder(-10)]
    public class SaveManager : MonoBehaviour
    {
        private static SaveManager _instance;
        public static SaveManager Instance => _instance;

        [SerializeField] private GameEventChannelSO saveDataChannel;
        [SerializeField] private GameSaveableDataListSO saveableList;
        [SerializeField] private AssetSaveDatabaseSO assetSaveDatabase;

        private Dictionary<string, LoadableDataSO> _assetDatabaseDict;

        private void Awake()
        {
            if (_instance != null)
                Debug.LogWarning("Save manager is already existing");
            else
                _instance = this;

            _assetDatabaseDict = assetSaveDatabase.saveDataList.ToDictionary(d => d.ID);

            saveDataChannel.AddListener<GameSaveDataEvent>(HandleSaveData);
            saveDataChannel.AddListener<GameLoadDataEvent>(HandleLoadData);
        }

        private void OnDestroy()
        {
            saveDataChannel.RemoveListener<GameSaveDataEvent>(HandleSaveData);
            saveDataChannel.RemoveListener<GameLoadDataEvent>(HandleLoadData);
        }

        private void HandleSaveData(GameSaveDataEvent evt)
        {
            SaveAllData();
        }

        private void HandleLoadData(GameLoadDataEvent evt)
        {
            LoadAllData();
        }

        public T GetAsset<T>(string dataInstanceID) where T : ScriptableObject
        {
            if (_assetDatabaseDict.TryGetValue(dataInstanceID, out LoadableDataSO asset))
            {
                return asset as T;
            }

            return null;
        }

        [ContextMenu("Test Save Data")]
        public void SaveAllData()
        {
            foreach (var saveable in saveableList.dataList)
            {
                saveable.SaveFile();
            }

            Debug.Log("Save all data request completed");
        }

        [ContextMenu("Test Load Data")]
        public void LoadAllData()
        {
            foreach (var saveable in saveableList.dataList)
            {
                saveable.LoadFile();
            }

            Debug.Log("Load all data Request completed");
        }

        [ContextMenu("Delete all Json")]
        public void DeleteAllJson()
        {
            foreach (var saveable in saveableList.dataList)
            {
                var path = saveable.GetPath();
                //Just destroy directory :D
                if (File.Exists(path))
                {
                    File.Delete(path);
                    Debug.Log($"Deleted {path}");
                }
                else
                {
                    Debug.Log($"File {path} does not exist");
                }
            }
        }

#if UNITY_EDITOR

        [ContextMenu("Get all asset")]
        public void GetAllAsset()
        {
            assetSaveDatabase?.GetAllData();
        }

#endif
    }
}