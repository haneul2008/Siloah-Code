using DependencyInjection.Runtime.Extensions;
using UnityEngine;

namespace DependencyInjection.Runtime.ProviderFactories
{
    internal class InstantiateObjectProvider : IProvide
    {
        public object GetInstance(Injector injector, object source)
        {
            if (source is not Object instantiatable)
            {
                Debug.LogError("instance is not object");
                return null;
            }

            return injector.Instantiate(instantiatable);
        }
    }
}
