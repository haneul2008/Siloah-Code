using UnityEngine;

namespace Code.Utility.Properties
{
    public enum PropertyType
    {
        Int,
        Float,
        Color,
        Vector
    }
    
    [CreateAssetMenu(fileName = "Property data", menuName = "SO/Property/PropertyData", order = 0)]
    public class PropertyDataSO : ScriptableObject
    {
        public PropertyType propertyType;
        public string propertyName;
        public int propertyHash;
        public bool isAnim;

        private void OnValidate()
        {
            MakeHash();
        }
        
        private void OnEnable()
        {
            MakeHash();
        }

        private void MakeHash()
        {
            if(isAnim)
                propertyHash = Animator.StringToHash(propertyName);
            else
                propertyHash = Shader.PropertyToID(propertyName);
        }
    }
}