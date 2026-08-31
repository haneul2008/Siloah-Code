using UnityEngine;
using UnityEngine.Rendering;

namespace Code.Entities.Modules
{
    public class EntitySpriteShadow : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetSpriter;
        [SerializeField] private bool activeShadow = true;
        
        private void Awake()
        {
            SetApplyShadow();
        }

        private void OnValidate()
        {
            SetApplyShadow();
        }

        private void SetApplyShadow()
        {
            if (targetSpriter == null) return;
            
            targetSpriter.shadowCastingMode = activeShadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
            targetSpriter.receiveShadows = activeShadow;
        }
    }
}