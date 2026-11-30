using System;
using Code.Core;
using Code.Skills.Core;
using Code.Statuses;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;
using UnityEngine;

namespace Code.Skills.SkillLogicFactories
{
    public class PrefabFactory<T> : IFactory<T>
    {
        [SerializeField] private GameObject prefab;
        
        public T GetInstance(Injector injector)
        {
            GameObject instance = InjectorExtensions.HasInjectionTargets(prefab)
                ? injector.Instantiate(prefab)
                : GameObject.Instantiate(prefab);
            return instance.GetComponent<T>();
        }
    }

    [Serializable]
    public class SkillPrefabFactory : PrefabFactory<ISkillLogic> { }
    
    [Serializable]
    public class StatusPrefabFactory : PrefabFactory<Status> { }
}
