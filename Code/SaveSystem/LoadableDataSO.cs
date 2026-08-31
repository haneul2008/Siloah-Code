using UnityEditor;
using UnityEngine;

namespace Code.SaveSystem
{
    public class LoadableDataSO : ScriptableObject
    {
        [field: SerializeField] public string ID { get; private set; }
        
        private void OnEnable()
        {
#if UNITY_EDITOR
            ID = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(this));
#endif
        }

        private void OnValidate()
        {
#if UNITY_EDITOR
            ID = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(this));
#endif
        }
    }
}