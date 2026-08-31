using Code.Modules;
using Code.Souls.Core;
using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using UnityEngine;

namespace Code.Souls.FollowPets
{
    public class SoulTypeSetter : MonoBehaviour, IModule
    {
        [SerializeField] private bool useOutline = true;
        
        [Header("Properties")]
        [SerializeField] private PropertyDataSO useOutLineData;
        [SerializeField] private PropertyDataSO outLineColorData;

        [Header("Color")]
        [SerializeField] private SoulColorPalette colorPalette;
        
        private ShaderPropertyModule _propertyModule;
        
        public void Initialize(ModuleOwner owner)
        {
            _propertyModule = owner.GetModule<ShaderPropertyModule>();
            
            Debug.Assert(_propertyModule != null, $"property module is not found : {owner.name}");
        }

        public void SetUp(SoulType type)
        {
            if (!useOutline) return;
            
            SetOutline(colorPalette.GetSoulColor(type), true);
        }

        public void SetOutline(Color color, bool active)
        {
            _propertyModule.SetValue(useOutLineData, active ? 1 : 0);
            _propertyModule.SetValue(outLineColorData, color);
        }
    }
}