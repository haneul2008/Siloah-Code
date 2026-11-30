using System;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditorInternal;
#endif
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DependencyInjection.Runtime
{
    [CreateAssetMenu(fileName = "Dependency registry", menuName = "SO/DI/Registry", order = 900)]
    public class DependencyRegistryDataSO : ScriptableObject
    {
        [Serializable]
        private struct SOProvideTarget
        {
            public ProvideType provideType;
            public ScriptableObject asset;
        }

        [Serializable]
        private struct ClassProvideTarget
        {
            public ProvideType provideType;
#if UNITY_EDITOR
            [ClassProviderDropdown]
#endif
            public string typeName;
        }

        public bool isCompileInjectionCodeOnAwake;

        [SerializeField] private List<SOProvideTarget> soTargets = new List<SOProvideTarget>();
        [SerializeField] private List<GameObject> prefabTargets = new List<GameObject>();
        [SerializeField] private List<ClassProvideTarget> classTargets = new List<ClassProvideTarget>();
        [SerializeField] private List<string> additionalAssemblyNames = new List<string>();

#if UNITY_EDITOR
        [SerializeField] private List<AssemblyDefinitionAsset> additionalAssemblyDefinition = new List<AssemblyDefinitionAsset>();
#endif

        internal IEnumerable<ProvideInfo> AllAssetTargets { get; private set; }
        public IEnumerable<string> AdditionalAssemblyNames => additionalAssemblyNames;

        public static bool IsProvideTarget(Type type) =>
            type != null && Attribute.IsDefined(type, typeof(ProvideAttribute));

        public static bool IsClassProvideTarget(Type type) =>
            IsProvideTarget(type) && type.IsClass && type.IsAbstract == false && type.ContainsGenericParameters == false &&
            typeof(Object).IsAssignableFrom(type) == false && type.GetConstructor(Type.EmptyTypes) != null;

        private void OnEnable()
        {
            AllAssetTargets = Enumerable.Empty<ProvideInfo>()
                .Concat(GetSOProvideInfos())
                .Concat(GetPrefabProvideInfos())
                .Concat(GetClassProvideInfos());
        }

        private IEnumerable<ProvideInfo> GetSOProvideInfos()
        {
            return soTargets.Where(target => IsProvideTarget(target.asset.GetType()))
                .Select(soTarget => new ProvideInfo(soTarget.provideType, soTarget.asset));
        }

        private IEnumerable<ProvideInfo> GetPrefabProvideInfos()
        {
            return prefabTargets.SelectMany(prefab => prefab.GetComponents<MonoBehaviour>().Where(mono => IsProvideTarget(mono.GetType())))
                .Select(component => new ProvideInfo(ProvideType.InstantiatePrefab, component));
        }

        private IEnumerable<ProvideInfo> GetClassProvideInfos()
        {
            return classTargets.Where(target => IsProvideTarget(Type.GetType(target.typeName)))
                .Select(target => new ProvideInfo(target.provideType, Type.GetType(target.typeName)));
        }

#if UNITY_EDITOR
        private void OnValidate() => additionalAssemblyNames = additionalAssemblyDefinition.Select(asmdef => asmdef.name).ToList();
#endif
    }
}
