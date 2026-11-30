using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DependencyInjection.Runtime.Extensions
{
    public static class InjectorExtensions
    {
        #region Object instantiation section
        public static Object Instantiate(this Injector injector, Object obj, Vector3 position, Quaternion rotation)
            => InstantiateAndInject(injector, obj, source => Object.Instantiate(source, position, rotation));

        public static Object Instantiate(this Injector injector, Object obj, Transform parent)
            => InstantiateAndInject(injector, obj, source => Object.Instantiate(source, parent));

        public static Object Instantiate(this Injector injector, Object obj)
            => InstantiateAndInject(injector, obj, Object.Instantiate);

        public static GameObject Instantiate(this Injector injector, GameObject gameObject, Vector3 position, Quaternion rotation)
            => (GameObject)injector.Instantiate((Object)gameObject, position, rotation);

        public static GameObject Instantiate(this Injector injector, GameObject gameObject, Transform parent)
            => (GameObject)injector.Instantiate((Object)gameObject, parent);

        public static GameObject Instantiate(this Injector injector, GameObject gameObject)
            => (GameObject)injector.Instantiate((Object)gameObject);

        private static Object InstantiateAndInject(Injector injector, Object source, Func<Object, Object> instantiate)
        {
            GameObject sourceGameObject = GetGameObject(source);
            bool wasActive = sourceGameObject != null && sourceGameObject.activeSelf;
            Object instance;

            if (wasActive)
                sourceGameObject.SetActive(false);

            instance = instantiate?.Invoke(source);

            if (wasActive && sourceGameObject != null)
                sourceGameObject.SetActive(true);

            GameObject instanceGameObject = GetGameObject(instance);

            if (instanceGameObject != null)
            {
                TryInjectToGameObject(injector, instanceGameObject);
                instanceGameObject.SetActive(wasActive);
            }
            else
            {
                injector.TryInject(instance);
            }

            return instance;
        }

        private static GameObject GetGameObject(Object instance)
            => instance is Component component && component != null ? component.gameObject : instance as GameObject;

        public static bool HasInjectionTargets(Object source)
        {
            if (source == null) return false;

            GameObject root = GetGameObject(source);

            foreach (MonoBehaviour component in root.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component != null && Injector.HasInjectableMembers(component))
                    return true;
            }

            return false;
        }

        private static void TryInjectToGameObject(Injector injector, GameObject instance)
        {
            foreach (MonoBehaviour component in instance.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component != null)
                    injector.TryInject(component);
            }
        }
        #endregion

        #region Class instantiation section
        public static T CreateAndInject<T>(this Injector injector, T instance) where T : class
        {
            injector.TryInject(instance);
            return instance;
        }
        #endregion
    }
}
