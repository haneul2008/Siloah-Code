using DependencyInjection.Runtime.Extensions;
using DependencyInjection.Runtime;
using System.Collections.Generic;
using System.Linq;
using Code.Contexts.Combats;
using Code.Enemies.Core.Addon.HitAddon;
using Code.Entities;
using Code.Modules;
using UnityEngine;

namespace Code.Enemies.Core.Addon
{
    public class EnemyAddonController : MonoBehaviour, IModule, IAfterInitModule, IEnemyDataSettable
    {
        [Inject] private Injector _injector;

        private List<EnemyAddonSO> _addonList;
        private EnemyHitAddonSO _enemyHitAddon;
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
            _enemyHitAddon = null;

            if (enemyData.enemyAddonList == null || enemyData.enemyAddonList.Any(so => !so))
                return;
            
            _addonList = enemyData.enemyAddonList.Select(so =>
            {
                EnemyAddonSO addon = Instantiate(so);
                if (Injector.HasInjectableMembers(addon))
                    _injector.CreateAndInject(addon);

                if (so is EnemyHitAddonSO)
                {
                    _enemyHitAddon = addon as EnemyHitAddonSO;
                }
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
            if (IsActiveAddon)
            {
                foreach (var addon in _addonList)
                    addon.Deactivate();
            }
            
            IsActiveAddon = false;
        }

        public void HitAddonFeedback(ref IDamageContext context)
        {
            _enemyHitAddon?.HitFeedback(ref context);
        }
    }
}
