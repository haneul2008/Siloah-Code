namespace DependencyInjection.Runtime
{
    internal interface IProvide
    {
        object GetInstance(Injector injector, object source);
    }
}
