using System;
using Code.Core;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.SkillLogicFactories
{
    [Serializable]
    public class PassiveLogicFactory : IFactory<ISkillLogic>
    {
        [SerializeReference, SubclassSelector] private ISkillLogic passiveLogic;
        
        public ISkillLogic GetInstance()
        {
            if (passiveLogic is ICloneable cloneable)
                return cloneable.Clone() as ISkillLogic;
            
            return passiveLogic;
        }
    }
}