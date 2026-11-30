using System.Collections.Generic;
using DependencyInjection.Runtime;
using GondrLib.ObjectPool.RunTime;
using UnityEngine;

namespace Work.Common.Core.GondrLib.ObjectPool.RunTime
{
    [DefaultExecutionOrder(-20), Provide(typeof(PoolManagerMono))]
    public class PoolManagerMono : MonoBehaviour
    {
        [Inject] private PoolManagerSO _poolData;
        [Inject] private Injector _injector;

        private readonly Dictionary<PoolItemSO, Pool> _pools = new();

        private void Awake()
        {
            GameObject inactiveStaging = new GameObject("Pool Staging");
            inactiveStaging.SetActive(false);
            inactiveStaging.transform.SetParent(transform, false);

            foreach (PoolItemSO item in _poolData.itemList)
            {
                if (item.prefab.GetComponent<IPoolable>() == null)
                {
                    Debug.LogError($"{item.prefab.name} does not have an IPoolable component.", item);
                    continue;
                }

                Transform poolParent = new GameObject(item.prefab.name).transform;
                poolParent.SetParent(transform);
                _pools.Add(item, new Pool(_injector, item.prefab, poolParent, inactiveStaging.transform, item.initCount));
            }
        }

        public T Pop<T>(PoolItemSO item) where T : IPoolable
        {
            return _pools.TryGetValue(item, out Pool pool) ? (T)pool.Pop() : default;
        }
        
        public void Push(IPoolable item)
        {
            if (_pools.TryGetValue(item.PoolItem, out Pool pool))
                pool.Push(item);
            else
                Debug.LogError($"Pooling item {item.PoolItem} does not exist", this);
        }
    }
}
