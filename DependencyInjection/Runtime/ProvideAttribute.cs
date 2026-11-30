using System;

namespace DependencyInjection.Runtime
{
    [AttributeUsage(AttributeTargets.Class)]
    public class ProvideAttribute : Attribute
    {
        public Type TargetType { get; private set; }

        public ProvideAttribute(Type type)
        {
            TargetType = type;
        }
    }
}
