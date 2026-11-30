using DependencyInjection.Runtime.ProviderFactories;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DependencyInjection.Runtime
{
    internal struct ProvideInfo
    {
        public ProvideType ProvideType { get; }
        public object Source { get; }

        public ProvideInfo(ProvideType provideType, object source)
        {
            ProvideType = provideType;
            Source = source;
        }
    }

    internal class Container
    {
        private static readonly Dictionary<ProvideType, IProvide> _providerPairs = new()
        {
            { ProvideType.CreateClassInstance, new CreateClassInstanceProvider() },
            { ProvideType.InstantiatePrefab, new InstantiateObjectProvider() },
            { ProvideType.Singleton, new SingletonProvider() }
        };

        private readonly Dictionary<Type, ProvideInfo> _registryPairs = new();
        private readonly HashSet<Type> _resolving = new();
        private readonly Injector _injector;

        public Container(Injector injector) => _injector = injector;

        public void Register<T>() where T : class => Register(typeof(T));

        public void Register(Type type)
        {
            ProvideAttribute attribute = GetProvideAttribute(type);
            if (typeof(Object).IsAssignableFrom(type))
                Debug.LogError($"{type} must be C# class");

            RegisterClass(type, attribute);
        }

        public void Register(ProvideType provideType, object source)
        {
            if (source == null) return;

            Type type = source as Type ?? source.GetType();
            if (source is Type)
            {
                if (provideType == ProvideType.Singleton)
                    source = Activator.CreateInstance(type);
                else if (provideType != ProvideType.CreateClassInstance)
                    throw new InvalidOperationException($"Class {type} cannot use provider {provideType}.");
            }

            AddRegistration(type, provideType, GetProvideAttribute(type), source);
        }

        public T Resolve<T>() => (T)Resolve(typeof(T));

        public object Resolve(Type serviceType)
        {
            if (_registryPairs.TryGetValue(serviceType, out ProvideInfo info) == false)
                Debug.LogError($"No provider is registered : {serviceType}");

            if (_resolving.Add(serviceType) == false)
                throw new InvalidOperationException($"Circular dependency detected while resolving {serviceType}.");

            using var resolution = new ResolutionScope(_resolving, serviceType);
            return _providerPairs[info.ProvideType].GetInstance(_injector, info.Source);
        }

        public void InjectClassSingletons()
        {
            foreach (ProvideInfo info in _registryPairs.Values)
            {
                if (info.ProvideType == ProvideType.Singleton && info.Source is not Object)
                    _injector.TryInject(info.Source);
            }
        }

        private void RegisterClass(Type type, ProvideAttribute attribute)
        {
            if (type.IsClass == false || type.IsAbstract || type.ContainsGenericParameters)
            {
                Debug.LogError($"{type} must C# class with public default constructor.");
                return;
            }

            AddRegistration(type, ProvideType.CreateClassInstance, attribute, type);
        }

        private void AddRegistration(Type type, ProvideType provideType, ProvideAttribute attribute, object source)
        {
            Type serviceType = attribute.TargetType;
            if (serviceType == null || serviceType.IsAssignableFrom(type) == false)
                Debug.LogError($"{type} cant provide by {serviceType}");

            _registryPairs.TryAdd(serviceType, new ProvideInfo(provideType, source));
        }

        private static ProvideAttribute GetProvideAttribute(Type type) => type.GetCustomAttribute<ProvideAttribute>();

        private readonly struct ResolutionScope : IDisposable
        {
            private readonly HashSet<Type> _resolving;
            private readonly Type _serviceType;

            public ResolutionScope(HashSet<Type> resolving, Type serviceType)
            {
                _resolving = resolving;
                _serviceType = serviceType;
            }

            public void Dispose() => _resolving.Remove(_serviceType);
        }
    }
}
