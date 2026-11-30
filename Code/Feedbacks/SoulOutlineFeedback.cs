using Code.Souls;
using Code.Souls.Core;
using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using UnityEngine;
using DependencyInjection.Runtime;

namespace Feedbacks
{
    public class SoulOutlineFeedback : Feedback
    {
        [Header("Properties")]
        [Inject] private ShaderPropertyManagerSO propertyManager;
        [SerializeField] private SpriteRenderer visual;
        [SerializeField] PropertyDataSO propertyData;
        
        [Header("Souls")]
        [SerializeField] private Transform owner;

        [SerializeField] private SoulColorPalette soulPalette;
        
        private MaterialPropertyBlock _propertyBlock;
        private ISoulTypeSettable _soulTypeSettable;

        private void Awake()
        {
            _propertyBlock = new MaterialPropertyBlock();
            _soulTypeSettable = owner.GetComponentInChildren<ISoulTypeSettable>();
        }
        
        public override void PlayFeedback()
        {
            Color color = soulPalette.GetSoulColor(_soulTypeSettable.CurrentSoulType);
            propertyManager.SetProperty(visual, _propertyBlock, propertyData, color);
        }

        public override void StopFeedback()
        {
            propertyManager.SetProperty(visual, _propertyBlock, propertyData, Color.white);
        }
    }
}