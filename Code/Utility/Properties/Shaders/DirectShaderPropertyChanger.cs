using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Utility.Properties.Shaders
{
    [Serializable]
    public struct PropertyChangeData
    {
        public PropertyDataSO propertyData;
        public Color colorValue;
        public int intValue;
        public float floatValue;
        public Vector4 vectorValue;

        public object GetValue()
            => propertyData.propertyType switch
            {
                PropertyType.Color => colorValue,
                PropertyType.Int => intValue,
                PropertyType.Float => floatValue,
                PropertyType.Vector => vectorValue,
                _ => null
            };
    }

    [ExecuteAlways]
    public class DirectShaderPropertyChanger : BaseShaderPropertyChanger
    {
        [SerializeField] private List<PropertyChangeData> changes;

        private void Start()
        {
            if (changes == null || changes.Count == 0) return;

            ResolveTargetRenderer();
            InitPropertyBlock();
            Change();
        }

        public void Change()
        {
            if (changes == null || changes.Count == 0) return;

            foreach (PropertyChangeData change in changes)
            {
                if (change.propertyData == null) continue;

                SetValue(change.propertyData, change.GetValue());
            }
        }

#if UNITY_EDITOR
        private const string LegacyRuntimeSaveKeyPrefix = "SavePixelate_";
        private const string RuntimeSaveKeyPrefix = "DirectShaderPropertyChanger_Runtime_";

        private void OnDisable()
        {
            if (Application.isPlaying == false) return;

            SaveRuntimeChanges();
            ClearLegacyRuntimeSave();
        }

        private void OnEnable()
        {
            if (Application.isPlaying) return;

            RestoreRuntimeChanges();
            ClearLegacyRuntimeSave();
            Preview();
        }

        private void SaveRuntimeChanges()
        {
            string key = GetRuntimeSaveKey();
            if (string.IsNullOrEmpty(key)) return;

            UnityEditor.SessionState.SetString(key, JsonUtility.ToJson(this));
        }

        private void RestoreRuntimeChanges()
        {
            string key = GetRuntimeSaveKey();
            if (string.IsNullOrEmpty(key)) return;

            string json = UnityEditor.SessionState.GetString(key, string.Empty);
            if (string.IsNullOrEmpty(json)) return;

            UnityEditor.Undo.RecordObject(this, "Restore Runtime Property Changes");
            JsonUtility.FromJsonOverwrite(json, this);
            UnityEditor.EditorUtility.SetDirty(this);

            if (UnityEditor.PrefabUtility.IsPartOfPrefabInstance(this))
            {
                UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
            }

            UnityEditor.SessionState.SetString(key, string.Empty);
        }

        private string GetRuntimeSaveKey()
        {
            UnityEditor.GlobalObjectId globalObjectId = UnityEditor.GlobalObjectId.GetGlobalObjectIdSlow(this);
            string globalObjectIdString = globalObjectId.ToString();

            return string.IsNullOrEmpty(globalObjectIdString)
                ? null
                : $"{RuntimeSaveKeyPrefix}{globalObjectIdString}";
        }

        private void ClearLegacyRuntimeSave()
        {
            string key = $"{LegacyRuntimeSaveKeyPrefix}{GetInstanceID()}";

            if (PlayerPrefs.HasKey(key) == false) return;

            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        private void OnValidate() => Preview();

        private void Preview()
        {
            if (changes == null || changes.Count == 0) return;

            ResolveTargetRenderer();

            InitPropertyBlock();
            Change();
        }
#endif
    }
}
