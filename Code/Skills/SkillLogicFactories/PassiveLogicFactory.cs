using System;
using Code.Core;
using Code.Skills.Core;
using DependencyInjection.Runtime;
using DependencyInjection.Runtime.Extensions;
using UnityEngine;

namespace Code.Skills.SkillLogicFactories
{
    [Serializable]
    public class PassiveLogicFactory : IFactory<ISkillLogic>
    {
        [SerializeReference, SubclassSelector] private ISkillLogic passiveLogic;
        
        public ISkillLogic GetInstance(Injector injector)
        {
            ISkillLogic logic = passiveLogic is ICloneable cloneable ? (ISkillLogic)cloneable.Clone() : passiveLogic;
            return Injector.HasInjectableMembers(logic) ? injector.CreateAndInject(logic) : logic;
        }
    }
}
