namespace DependencyInjection.Runtime.ProviderFactories
{
    internal class SingletonProvider : IProvide
    {
        public object GetInstance(Injector injector, object source) => source;
    }
}
