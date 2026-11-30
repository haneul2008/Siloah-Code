using System.Collections.Generic;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;
using UnityEngine;

namespace GondrLib.ObjectPool.RunTime
{
    public class Pool
    {
        private readonly Stack<(IPoolable Item, bool IsInitialized)> _pool;
        private readonly Transform _parent;
        private readonly Transform _inactiveStaging;
        private readonly GameObject _prefab;
        private readonly Injector _injector;

        public Pool(Injector injector, GameObject prefab, Transform parent, Transform inactiveStaging, int count)
        {
            _pool = new Stack<(IPoolable Item, bool IsInitialized)>(count);
            _parent = parent;
            _inactiveStaging = inactiveStaging;
            _prefab = prefab;
            _injector = injector;

            for (int i = 0; i < count; i++)
                _pool.Push((CreateItem(), false));
        }

        private IPoolable CreateItem()
        {
            GameObject instance = Object.Instantiate(_prefab, _inactiveStaging);
            instance.SetActive(false);
            instance.transform.SetParent(_parent, false);
            return instance.GetComponent<IPoolable>();
        }

        public IPoolable Pop()
        {
            (IPoolable item, bool isInitialized) = _pool.Count == 0 ? (CreateItem(), false) : _pool.Pop();
            if (!isInitialized)
            {
                try
                {
                    foreach (MonoBehaviour component in item.GameObject.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (component != null && Injector.HasInjectableMembers(component))
                            _injector.CreateAndInject(component);
                    }

                    item.SetUpPool(this);
                }
                catch
                {
                    Object.Destroy(item.GameObject);
                    throw;
                }
            }

            item.GameObject.SetActive(true);
            item.ResetItem();
            return item;
        }

        public void Push(IPoolable item)
        {
            if (item == null || item is Object unityItem && unityItem == null) return;

            GameObject instance = item.GameObject;
            if (instance == null) return;
            if (_parent == null)
            {
                Object.Destroy(instance);
                return;
            }

            instance.transform.SetParent(_parent);
            instance.SetActive(false);
            _pool.Push((item, true));
        }
    }
}
