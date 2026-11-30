using DependencyInjection.Runtime;
using UnityEngine;

namespace Code.Utility.Properties.Shaders
{
    public abstract class BaseShaderPropertyChanger : MonoBehaviour
    {
        [Inject] private ShaderPropertyManagerSO _propertyManager;
#if UNITY_EDITOR
        [SerializeField] private ShaderPropertyManagerSO propertyManager;
#endif
        [SerializeField] protected Renderer targetRenderer;
        [SerializeField] protected int index = -1;
        
        protected MaterialPropertyBlock _propertyBlock;

        private ShaderPropertyManagerSO PropertyManager
        {
            get
            {
#if UNITY_EDITOR
                if (!Application.IsPlaying(gameObject)) return propertyManager;
#endif
                return _propertyManager;
            }
        }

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

            if (PropertyManager == null || targetRenderer == null || propertyData == null) return;

            PropertyManager.SetProperty(targetRenderer, _propertyBlock, propertyData, newValue, index);
        }
        
        public virtual T GetValue<T>(PropertyDataSO propertyData)
        {
            ResolveTargetRenderer();
            InitPropertyBlock();

            if (PropertyManager == null || targetRenderer == null || propertyData == null) return default;

            return PropertyManager.GetPropertyValue<T>(targetRenderer, _propertyBlock, propertyData, index);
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
