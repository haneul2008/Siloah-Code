namespace Code.Core
{
    public interface IFactory<out T>
    {
        public T GetInstance();
    }
}