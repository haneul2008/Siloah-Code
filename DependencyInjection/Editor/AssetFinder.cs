using System.Collections.Generic;
using System;
using System.Linq;
using DependencyInjection.Runtime;
using UnityEditor;
using Object = UnityEngine.Object;

namespace DependencyInjection.Editor
{
    public static class AssetFinder
    {
        public static List<T> GetAllAssetsOfType<T>(string typeName = null) where T : Object
        {
            List<T> assetList = new List<T>();

            string filter = "t:" + (typeName ?? typeof(T).Name);
            string[] guids = AssetDatabase.FindAssets(filter);

            foreach (string guid in guids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);

                T asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);

                if (asset != null)
                    assetList.Add(asset);
            }

            return assetList;
        }

        internal static IEnumerable<string> GetClassProvideTargetNames() => TypeCache.GetTypesWithAttribute<ProvideAttribute>()
            .Where(DependencyRegistryDataSO.IsClassProvideTarget)
            .Select(type => $"{type.FullName}, {type.Assembly.GetName().Name}")
            .OrderBy(typeName => typeName, StringComparer.Ordinal);
    }
}
