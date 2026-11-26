using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Code.Utility.Editor
{
    [CustomPropertyDrawer(typeof(TypeSelectorAttribute))]
    public sealed class TypeSelectorDrawer : PropertyDrawer
    {
        private const string UIAssetPath = "Assets/Code/Utility/Editor/TypeSelectorCustomEditor.uxml";
        private const string InvalidFieldMessage = "TypeSelector requires a string field.";
        private static readonly Dictionary<(Type, bool), Type[]> TypeCacheByFilter = new Dictionary<(Type, bool), Type[]>();

        // SubclassSelector renders child fields through IMGUI, even in the default Inspector.
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            using (new EditorGUI.PropertyScope(position, label, property))
            {
                if (property.propertyType != SerializedPropertyType.String)
                {
                    EditorGUI.LabelField(position, label, new GUIContent(InvalidFieldMessage));
                    return;
                }

                List<string> choices = GetTypeChoices((TypeSelectorAttribute)attribute, property.stringValue);
                GUIContent[] displayNames = choices.Select(typeName => new GUIContent(GetTypeDisplayName(typeName))).ToArray();

                bool previousMixedValue = EditorGUI.showMixedValue;
                try
                {
                    EditorGUI.showMixedValue = property.hasMultipleDifferentValues;
                    EditorGUI.BeginChangeCheck();
                    int selectedIndex = EditorGUI.Popup(position, label, choices.IndexOf(property.stringValue), displayNames);
                    if (EditorGUI.EndChangeCheck() && selectedIndex >= 0)
                        property.stringValue = choices[selectedIndex];
                }
                finally
                {
                    EditorGUI.showMixedValue = previousMixedValue;
                }
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
            => EditorGUIUtility.singleLineHeight;

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            if (property.propertyType != SerializedPropertyType.String)
                return new HelpBox(InvalidFieldMessage, HelpBoxMessageType.Error);

            VisualTreeAsset uiAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(UIAssetPath);
            VisualElement root = new VisualElement();
            if (uiAsset != null)
                uiAsset.CloneTree(root);

            DropdownField dropdown = root.Q<DropdownField>("TypeDropdown");
            if (dropdown == null)
            {
                dropdown = new DropdownField { name = "TypeDropdown" };
                root.Add(dropdown);
            }

            var selector = (TypeSelectorAttribute)attribute;
            dropdown.label = property.displayName;
            dropdown.tooltip = property.tooltip;
            dropdown.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            dropdown.choices = GetTypeChoices(selector, property.stringValue);
            dropdown.formatListItemCallback = GetTypeDisplayName;
            dropdown.formatSelectedValueCallback = GetTypeDisplayName;
            dropdown.BindProperty(property);
            dropdown.TrackPropertyValue(property, changed =>
                dropdown.choices = GetTypeChoices(selector, changed.stringValue));

            return root;
        }

        private static List<string> GetTypeChoices(TypeSelectorAttribute selector, string currentType)
        {
            var choices = new List<string> { string.Empty };
            foreach (Type type in GetTypes(selector))
            {
                // Existing assets store FullName. Preserve it until a different type is selected.
                choices.Add(type.FullName == currentType ? currentType : type.AssemblyQualifiedName);
            }

            // Preserve unresolved values as well, so merely opening the Inspector never rewrites them.
            if (!string.IsNullOrEmpty(currentType) && !choices.Contains(currentType))
                choices.Add(currentType);

            return choices;
        }

        private static string GetTypeDisplayName(string typeName)
        {
            if (string.IsNullOrEmpty(typeName))
                return "(None)";

            int assemblySeparator = typeName.IndexOf(',');
            return assemblySeparator < 0 ? typeName : typeName.Substring(0, assemblySeparator);
        }

        private static Type[] GetTypes(TypeSelectorAttribute selector)
        {
            var key = (selector.BaseType, selector.IncludeBaseType);
            if (!TypeCacheByFilter.TryGetValue(key, out Type[] types))
            {
                IEnumerable<Type> candidates = TypeCache.GetTypesDerivedFrom(selector.BaseType);
                if (selector.IncludeBaseType)
                    candidates = candidates.Append(selector.BaseType);

                // Abstract types are valid filters when a mission also matches their subclasses.
                types = candidates.Where(type => !type.ContainsGenericParameters)
                    .OrderBy(type => type.FullName, StringComparer.Ordinal)
                    .ThenBy(type => type.Assembly.FullName, StringComparer.Ordinal)
                    .ToArray();
                TypeCacheByFilter.Add(key, types);
            }

            return types;
        }
    }
}
