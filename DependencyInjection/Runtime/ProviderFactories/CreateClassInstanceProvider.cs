using DependencyInjection.Runtime.Extensions;
using System;

namespace DependencyInjection.Runtime.ProviderFactories
{
    internal class CreateClassInstanceProvider : IProvide
    {
        public object GetInstance(Injector injector, object source)
        {
            Type type = source as Type ?? source.GetType();
            return injector.CreateAndInject(Activator.CreateInstance(type));
        }
    }
}
