using UnityEngine;

namespace Code.SaveSystem
{
    public abstract class SaveableBaseSO : ScriptableObject
    {
        [SerializeField] private string folderName;

        public string Path => System.IO.Path.Combine(Application.persistentDataPath, folderName);
        public const string JsonKey = ".json";
        public virtual string GetPath(string fileName = "") => System.IO.Path.Combine(Path, $"{fileName}{JsonKey}");

        public abstract void SaveFile();
        public abstract void LoadFile();
    }
}