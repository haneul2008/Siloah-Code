using System.Collections.Generic;
using System.Linq;
using Code.Entities;
using Code.Modules;
using UnityEngine;

namespace Code.Enemies.Core.Addon
{
    public class EnemyAddonController : MonoBehaviour, IModule, IAfterInitModule, IEnemyDataSettable
    {
        private List<EnemyAddonSO> _addonList;
        private Enemy _enemy;

        public bool IsActiveAddon { get; private set; }
        
        public void Initialize(ModuleOwner owner)
        {
            _enemy = owner as Enemy;
        }
        
        public void AfterInitialize()
        {
            _enemy.OnDeadEvent.AddListener(HandleDeadEvent);
        }

        public void SetEnemyData(EnemyDataSO enemyData)
        {
            _addonList = enemyData.enemyAddonList.Select(so =>
            {
                var addon = so.Clone() as EnemyAddonSO;
                addon?.ActiveAddon(_enemy);
                return addon;
            }).ToList();

            IsActiveAddon = true;
        }

        private void Update()
        {
            if (IsActiveAddon)
            {
                foreach (var addon in _addonList)
                    addon.UpdateAddon();
            }
        }
        
        private void HandleDeadEvent(Entity entity)
        {
            IsActiveAddon = false;
            
            foreach (var addon in _addonList)
                addon.Deactivate();
        }
    }
}
