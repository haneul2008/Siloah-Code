using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using UnityEngine;

namespace DependencyInjection.Runtime
{
    [DefaultExecutionOrder(-1000), Provide(typeof(Injector))]
    public class Injector : MonoBehaviour
    {
        private class InjectionPlan
        {
            public Type[] RequiredTypes { get; }
            public Action<object, object[]> Inject { get; }

            public InjectionPlan(Type[] requiredTypes, Action<object, object[]> inject)
            {
                RequiredTypes = requiredTypes;
                Inject = inject;
            }
        }

        [SerializeField] private DependencyRegistryDataSO registryData;

        private Container _container;

        private const BindingFlags InjectMemberFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
        private static readonly Dictionary<Type, MemberInfo[]> _injectMemberPairs = new();
        private static Dictionary<Type, InjectionPlan> _injectExpressionPairs;

        public static bool HasInjectableMembers(object instance) =>
            instance != null && GetInjectMembers(instance.GetType()).Length > 0;

        private void Awake()
        {
            Debug.Assert(registryData != null, "Registry data is null");

            if(registryData.isCompileInjectionCodeOnAwake)
                _injectExpressionPairs ??= BuildInjectExpressions(registryData.AdditionalAssemblyNames);
            else
                _injectExpressionPairs ??= new Dictionary<Type, InjectionPlan>();

            _container = new Container(this);

            _container.Register(ProvideType.Singleton, this);

            foreach (ProvideInfo assetTarget in registryData.AllAssetTargets)
                _container.Register(assetTarget.ProvideType, assetTarget.Source);

            foreach (MonoBehaviour target in FindMonoBehaviours().Where(mono => Attribute.IsDefined(mono.GetType(), typeof(ProvideAttribute))))
                _container.Register(ProvideType.Singleton, target);

            _container.InjectClassSingletons();

            foreach (MonoBehaviour client in FindMonoBehaviours().Where(mono => GetInjectMembers(mono.GetType()).Length > 0))
                TryInject(client);
        }

        internal bool TryInject(object instance)
        {
            if (instance == null || _container == null) return false;

            Type clientType = instance.GetType();
            if (_injectExpressionPairs.TryGetValue(clientType, out InjectionPlan plan) == false)
            {
                plan = CreateInjectionPlan(clientType);
                _injectExpressionPairs.Add(clientType, plan);
            }

            if (plan == null || plan.RequiredTypes.Length == 0) return false;

            object[] dependencies = new object[plan.RequiredTypes.Length];

            for (int index = 0; index < dependencies.Length; index++)
                dependencies[index] = _container.Resolve(plan.RequiredTypes[index]);

            plan.Inject?.Invoke(instance, dependencies);
            return true;
        }

        private static Dictionary<Type, InjectionPlan> BuildInjectExpressions(IEnumerable<string> additionalAssemblyNames)
        {
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            HashSet<string> targetAssemblies = new HashSet<string>(additionalAssemblyNames) { "Assembly-CSharp" };

            Dictionary<Type, InjectionPlan> plans = new Dictionary<Type, InjectionPlan>();

            foreach (Assembly assembly in assemblies)
            {
                if (targetAssemblies.Contains(assembly.GetName().Name) == false) continue;

                foreach (Type type in assembly.GetTypes())
                {
                    InjectionPlan plan = CreateInjectionPlan(type);

                    if(plan == null) continue;

                    plans.Add(type, plan);
                }
            }

            return plans;
        }

        private static InjectionPlan CreateInjectionPlan(Type clientType)
        {
            if (clientType.IsClass == false || clientType.IsAbstract || clientType.ContainsGenericParameters) return null;

            ParameterExpression instance = Expression.Parameter(typeof(object), "instance");
            ParameterExpression dependencies = Expression.Parameter(typeof(object[]), "dependencies");
            UnaryExpression target = Expression.Convert(instance, clientType);
            List<Type> requiredTypes = new List<Type>();
            List<Expression> elements = new List<Expression>();

            MemberInfo[] members = GetInjectMembers(clientType);

            if (members.Length == 0) return null;

            foreach (FieldInfo field in members.OfType<FieldInfo>())
                elements.Add(Expression.Assign(Expression.Field(target, field), GetProvideTypeExpression(field.FieldType)));

            foreach (MethodInfo method in members.OfType<MethodInfo>())
            {
                IEnumerable<Expression> arguments = method.GetParameters().Select(parameter => GetProvideTypeExpression(parameter.ParameterType));
                elements.Add(Expression.Call(target, method, arguments));
            }

            Expression<Action<object, object[]>> lambda = Expression.Lambda<Action<object, object[]>>(Expression.Block(elements), instance, dependencies);

            return new InjectionPlan(requiredTypes.ToArray(), lambda.Compile());

            Expression GetProvideTypeExpression(Type type)
            {
                int index = requiredTypes.IndexOf(type);
                if (index == -1)
                {
                    index = requiredTypes.Count;
                    requiredTypes.Add(type);
                }

                return Expression.Convert(Expression.ArrayIndex(dependencies, Expression.Constant(index)), type);
            }
        }

        private static MemberInfo[] GetInjectMembers(Type type)
        {
            if (_injectMemberPairs.TryGetValue(type, out MemberInfo[] cachedMembers)) return cachedMembers;

            List<MemberInfo> members = new List<MemberInfo>();

            for (Type current = type; current != null; current = current.BaseType)
            {
                members.AddRange(current.GetFields(InjectMemberFlags).Where(field => field.IsDefined(typeof(InjectAttribute), false)));
                members.AddRange(current.GetMethods(InjectMemberFlags).Where(method => method.IsDefined(typeof(InjectAttribute), false)));
            }

            MemberInfo[] result = members.ToArray();
            _injectMemberPairs.Add(type, result);
            return result;
        }

        private MonoBehaviour[] FindMonoBehaviours() => FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None);
    }
}
