using DependencyInjection.Runtime;

namespace Code.Core
{
    public interface IFactory<out T>
    {
        T GetInstance(Injector injector);
    }
}
