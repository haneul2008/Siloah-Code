using System;
using UnityEngine;

namespace Code.Utility
{
    [AttributeUsage(AttributeTargets.Field)]
    public sealed class TypeSelectorAttribute : PropertyAttribute
    {
        public Type BaseType { get; }
        public bool IncludeBaseType { get; set; }

        public TypeSelectorAttribute(Type baseType)
        {
            BaseType = baseType ?? throw new ArgumentNullException(nameof(baseType));
        }
    }
}
