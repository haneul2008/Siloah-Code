using DependencyInjection.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace DependencyInjection.Editor
{
    [CustomEditor(typeof(DependencyRegistryDataSO))]
    public class DependencyRegistryCustomEditor : UnityEditor.Editor
    {
        [SerializeField] private VisualTreeAsset uiAsset = default;

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = new VisualElement();
            uiAsset.CloneTree(root);

            Foldout assemblyNames = root.Q<Foldout>("AdditionalAssemblyNames");
            HandleValueChanged(serializedObject);
            root.TrackSerializedObjectValue(serializedObject, HandleValueChanged);

            Button findTargetsBtn = root.Q<Button>("FindProvideTargetBtn");
            findTargetsBtn.clicked += HandleFIndBtnClicked;

            return root;

            void HandleValueChanged(SerializedObject registryObject)
            {
                RefreshAssemblyNames(registryObject, root, assemblyNames);
            }
        }

        private void HandleFIndBtnClicked()
        {
            List<ScriptableObject> scriptableObjects = AssetFinder.GetAllAssetsOfType<ScriptableObject>()
                .Where(so => DependencyRegistryDataSO.IsProvideTarget(so.GetType()))
                .ToList();
            List<GameObject> prefabs = AssetFinder.GetAllAssetsOfType<GameObject>("Prefab")
                .Where(prefab => DependencyRegistryDataSO.IsProvideTarget(prefab.GetComponent<MonoBehaviour>()?.GetType()))
                .ToList();
            List<string> classNames = AssetFinder.GetClassProvideTargetNames().ToList();

            serializedObject.Update();

            SerializedProperty soTargets = serializedObject.FindProperty("soTargets");
            soTargets.arraySize = scriptableObjects.Count;
            for (int index = 0; index < scriptableObjects.Count; index++)
            {
                SerializedProperty soTarget = soTargets.GetArrayElementAtIndex(index);
                soTarget.FindPropertyRelative("asset").objectReferenceValue = scriptableObjects[index];

                SerializedProperty provideType = soTarget.FindPropertyRelative("provideType");
                provideType.enumValueIndex = Array.IndexOf(provideType.enumNames, "Singleton");
            }

            SerializedProperty prefabTargets = serializedObject.FindProperty("prefabTargets");
            prefabTargets.arraySize = prefabs.Count;
            for (int index = 0; index < prefabs.Count; index++)
                prefabTargets.GetArrayElementAtIndex(index).objectReferenceValue = prefabs[index];

            SerializedProperty classTargets = serializedObject.FindProperty("classTargets");
            classTargets.arraySize = classNames.Count;
            for (int index = 0; index < classNames.Count; index++)
            {
                SerializedProperty classTarget = classTargets.GetArrayElementAtIndex(index);
                classTarget.FindPropertyRelative("typeName").stringValue = classNames[index];

                SerializedProperty provideType = classTarget.FindPropertyRelative("provideType");
                provideType.enumValueIndex = Array.IndexOf(provideType.enumNames, "CreateClassInstance");
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void RefreshAssemblyNames(SerializedObject registryObject, VisualElement root, Foldout assemblyNames)
        {
            DependencyRegistryDataSO registry = (DependencyRegistryDataSO)registryObject.targetObject;

            PropertyField assemblyDefinitionsField = root.Q<PropertyField>("AdditionalAssemblyDefinitions");

            bool isCompileOnAwake = registry.isCompileInjectionCodeOnAwake;

            SetVisible(assemblyDefinitionsField, isCompileOnAwake);
            SetVisible(assemblyNames, isCompileOnAwake);

            if (isCompileOnAwake == false) return;

            assemblyNames.Clear();
            foreach (string assemblyName in registry.AdditionalAssemblyNames)
                assemblyNames.Add(new Label($"• {assemblyName}"));
        }

        private void SetVisible(VisualElement element, bool isVisible) => element.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
    }

    [CustomPropertyDrawer(typeof(ClassProviderDropdownAttribute))]
    internal class ClassProviderDropdownDrawer : PropertyDrawer
    {
        private static readonly List<string> ClassChoices = AssetFinder.GetClassProvideTargetNames()
            .Prepend(string.Empty)
            .ToList();

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            var dropdown = new DropdownField(property.displayName)
            {
                bindingPath = property.propertyPath,
                choices = ClassChoices,
                formatListItemCallback = FormatChoice,
                formatSelectedValueCallback = FormatChoice
            };
            dropdown.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            return dropdown;
        }

        private static string FormatChoice(string typeName) => string.IsNullOrEmpty(typeName) ? "None" : typeName;
    }
}
