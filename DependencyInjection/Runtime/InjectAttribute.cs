using System;
using UnityEngine;

namespace DependencyInjection.Runtime
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Method)]
    public class InjectAttribute : Attribute
    {
    }
}
