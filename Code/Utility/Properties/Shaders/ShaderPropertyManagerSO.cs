using System;
using System.Collections.Generic;
using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Utility.Properties.Shaders
{
    [CreateAssetMenu(fileName = "Shader property manager", menuName = "SO/Property/ShaderPropertyManager", order = 0)]
    [Provide(typeof(ShaderPropertyManagerSO))]
    public class ShaderPropertyManagerSO : ScriptableObject
    {
        // Retained so existing manager assets keep their registered property list in the inspector.
        [SerializeField] private List<PropertyDataSO> properties;
        private static readonly HashSet<int> WarnedInvalidMaterialIndices = new HashSet<int>();

        public void SetProperty<T>(Renderer targetRenderer, MaterialPropertyBlock target, PropertyDataSO property, T newValue, int index = -1)
        {
            if (CanUseProperty(targetRenderer, target, property) == false) return;
            if (CanUseMaterialIndex(targetRenderer, index) == false) return;
            
            GetPropertyBlock(targetRenderer, target, index);

            switch (property.propertyType)
            {
                case PropertyType.Int:
                    if (newValue is int intValue)
                        target.SetInt(property.propertyHash, intValue);
                    else
                        Debug.LogWarning($"{property.name} expected an int value.", this);
                    break;
                case PropertyType.Float:
                    if (newValue is float floatValue)
                        target.SetFloat(property.propertyHash, floatValue);
                    else
                        Debug.LogWarning($"{property.name} expected a float value.", this);
                    break;
                case PropertyType.Color:
                    if (newValue is Color colorValue)
                        target.SetColor(property.propertyHash, colorValue);
                    else
                        Debug.LogWarning($"{property.name} expected a color value.", this);
                    break;
                case PropertyType.Vector:
                    if (newValue is Vector4 vectorValue)
                        target.SetVector(property.propertyHash, vectorValue);
                    else
                        Debug.LogWarning($"{property.name} expected a vector value.", this);
                    break;
                default:
                    Debug.LogWarning($"{property.name} has an unsupported property type.", this);
                    break;
            }

            SetPropertyBlock(targetRenderer, target, index);
        }

        public T GetPropertyValue<T>(Renderer targetRenderer, MaterialPropertyBlock target, PropertyDataSO property, int index = -1)
        {
            if (CanUseProperty(targetRenderer, target, property) == false) return default;
            if (CanUseMaterialIndex(targetRenderer, index) == false) return default;
            
            GetPropertyBlock(targetRenderer, target, index);

            object value;

            switch (property.propertyType)
            {
                case PropertyType.Int:
                    value = target.GetInt(property.propertyHash);
                    break;
                case PropertyType.Float:
                    value = target.GetFloat(property.propertyHash);
                    break;
                case PropertyType.Color:
                    value = target.GetColor(property.propertyHash);
                    break;
                case PropertyType.Vector:
                    value = target.GetVector(property.propertyHash);
                    break;
                default:
                    Debug.LogWarning($"{property.name} has an unsupported property type.", this);
                    return default;
            }

            if (value is T typedValue)
                return typedValue;

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (InvalidCastException)
            {
                Debug.LogWarning($"{property.name} could not be read as {typeof(T).Name}.", this);
                return default;
            }
        }

        private bool CanUseProperty(Renderer targetRenderer, MaterialPropertyBlock target, PropertyDataSO property)
        {
            if (targetRenderer == null)
            {
                Debug.LogWarning($"{name} tried to change a shader property without a target renderer.", this);
                return false;
            }

            if (target == null)
            {
                Debug.LogWarning($"{name} tried to change a shader property without a material property block.", this);
                return false;
            }

            if (property == null)
            {
                Debug.LogWarning($"{name} tried to change a shader property without property data.", this);
                return false;
            }

            return true;
        }

        private bool CanUseMaterialIndex(Renderer targetRenderer, int index)
        {
            if (index == -1) return true;

            if (index < 0)
            {
                LogInvalidMaterialIndexOnce(targetRenderer, index, $"{targetRenderer.name} tried to use invalid material property block index {index}.");
                return false;
            }

            int materialCount = targetRenderer.sharedMaterials?.Length ?? 0;
            if (index < materialCount) return true;

            LogInvalidMaterialIndexOnce(targetRenderer, index, $"{targetRenderer.name} tried to use material property block index {index}, but only has {materialCount} material slot(s).");
            return false;
        }

        private void LogInvalidMaterialIndexOnce(Renderer targetRenderer, int index, string message)
        {
            int key = (targetRenderer.GetInstanceID() * 397) ^ index;
            if (WarnedInvalidMaterialIndices.Add(key) == false) return;

            Debug.LogWarning(message, targetRenderer);
        }

        private void GetPropertyBlock(Renderer targetRenderer, MaterialPropertyBlock target, int index)
        {
            if (index == -1)
                targetRenderer.GetPropertyBlock(target);
            else
                targetRenderer.GetPropertyBlock(target, index);
        }
        
        private void SetPropertyBlock(Renderer targetRenderer, MaterialPropertyBlock target, int index)
        {
            if (index == -1)
                targetRenderer.SetPropertyBlock(target);
            else
                targetRenderer.SetPropertyBlock(target, index);
        }
    }
}
