using Code.Contexts;

namespace Code.Skills.Passives.ContextModifiers
{
    public interface IContextModify<in T> where T : IContext
    {
        public void Modify(T context);
    }
}