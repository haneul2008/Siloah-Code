using Code.Entities.Modules;
using Code.Modules;
using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using UnityEngine;

namespace Code.Enemies.Core.EnemyModules
{
    public class EnemyRenderer : EntityRenderer, IEnemyDataSettable
    {
        [SerializeField] private PropertyDataSO isDeadProperty;
        [SerializeField] private ShaderPropertyManagerSO propertyManager;
        
        private MaterialPropertyBlock _propertyBlock;

        public override void Initialize(ModuleOwner owner)
        {
            base.Initialize(owner);

            _propertyBlock = new MaterialPropertyBlock();
        }

        public void SetEnemyData(EnemyDataSO enemyData)
        {
            propertyManager.SetProperty(Visual, _propertyBlock, isDeadProperty, 0);
            Visual.enabled = true;
        }
    }
}