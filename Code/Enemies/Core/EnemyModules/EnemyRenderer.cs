using Code.Entities.Modules;
using Code.Modules;
using Code.Utility.Properties;
using Code.Utility.Properties.Shaders;
using UnityEngine;
using DependencyInjection.Runtime;

namespace Code.Enemies.Core.EnemyModules
{
    public class EnemyRenderer : EntityRenderer, IEnemyDataSettable
    {
        [SerializeField] private PropertyDataSO isDeadProperty;
        [Inject] private ShaderPropertyManagerSO propertyManager;
        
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