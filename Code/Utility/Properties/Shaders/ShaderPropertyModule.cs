using Code.Modules;
using UnityEngine;

namespace Code.Utility.Properties.Shaders
{
    public class ShaderPropertyModule : BaseShaderPropertyChanger, IModule
    {
        private ModuleOwner _owner;
        
        public void Initialize(ModuleOwner owner)
        {
            _owner = owner;
            InitPropertyBlock();
        }
        
        /*public void SetValueTo<T>(PropertyDataSO propertyData, T endValue, float duration)
            => DOTween.To(() => propertyManager.GetPropertyValue<T>(_targetMat, propertyData),
                value => propertyManager.SetProperty(_targetMat, propertyData, value),
                endValue, duration);*/
    }
}