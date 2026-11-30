using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using UnityEngine;
using DependencyInjection.Runtime;

namespace Feedbacks
{
    public class UseOutlineFeedback : Feedback
    {
        [Inject] private ShaderPropertyManagerSO propertyManager;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] PropertyDataSO propertyData;
        [SerializeField] private bool useOutline;
        
        private MaterialPropertyBlock _propertyBlock;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
        }
        
        public override void PlayFeedback()
        {
            propertyManager.SetProperty(visual, _propertyBlock, propertyData,  useOutline ? 1 : 0);
        }

        public override void StopFeedback()
        {
            propertyManager.SetProperty(visual, _propertyBlock, propertyData, 0);
        }
    }
}