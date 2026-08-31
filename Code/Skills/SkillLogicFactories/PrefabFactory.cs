using System;
using Code.Core;
using Code.Skills.Core;
using Code.Statuses;
using UnityEngine;

namespace Code.Skills.SkillLogicFactories
{
    public class PrefabFactory<T> : IFactory<T>
    {
        [SerializeField] private GameObject prefab;
        
        public T GetInstance()
        {
            GameObject instance = GameObject.Instantiate(prefab);
            return instance.GetComponent<T>();
        }
    }

    [Serializable]
    public class SkillPrefabFactory : PrefabFactory<ISkillLogic> { }
    
    [Serializable]
    public class StatusPrefabFactory : PrefabFactory<Status> { }
}