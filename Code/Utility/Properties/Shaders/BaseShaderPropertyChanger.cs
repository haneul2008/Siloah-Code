using UnityEngine;

namespace Code.Utility.Properties.Shaders
{
    public abstract class BaseShaderPropertyChanger : MonoBehaviour
    {
        [SerializeField] protected ShaderPropertyManagerSO propertyManager;
        [SerializeField] protected Renderer targetRenderer;
        [SerializeField] protected int index = -1;
        
        protected MaterialPropertyBlock _propertyBlock;

        protected void InitPropertyBlock()
        {
            _propertyBlock ??= new MaterialPropertyBlock();
        }
        
        protected void ResolveTargetRenderer()
        {
            if (TryGetComponent(out Renderer renderer))
            {
                targetRenderer = renderer;
                return;
            }

            if (targetRenderer == null)
                targetRenderer = GetComponentInChildren<Renderer>();
        }
        
        public virtual void SetValue<T>(PropertyDataSO propertyData, T newValue)
        {
            ResolveTargetRenderer();
            InitPropertyBlock();

            if (propertyManager == null || targetRenderer == null || propertyData == null) return;

            propertyManager.SetProperty(targetRenderer, _propertyBlock, propertyData, newValue, index);
        }
        
        public virtual T GetValue<T>(PropertyDataSO propertyData)
        {
            ResolveTargetRenderer();
            InitPropertyBlock();

            if (propertyManager == null || targetRenderer == null || propertyData == null) return default;

            return propertyManager.GetPropertyValue<T>(targetRenderer, _propertyBlock, propertyData, index);
        }

        public virtual void ClearValues()
        {
            ResolveTargetRenderer();
            InitPropertyBlock();

            if (targetRenderer == null) return;

            _propertyBlock.Clear();

            if (index == -1)
                targetRenderer.SetPropertyBlock(null);
            else if (index >= 0 && index < (targetRenderer.sharedMaterials?.Length ?? 0))
                targetRenderer.SetPropertyBlock(null, index);

            Entities.Modules.SpriteSortingDepthBias.NotifyRendererChanged(targetRenderer);
        }
    }
}
