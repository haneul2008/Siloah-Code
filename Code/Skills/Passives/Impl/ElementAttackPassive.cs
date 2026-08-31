using System;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Entities;
using Code.Modules;
using Code.Skills.Core;
using Code.Skills.Passives.Base;
using Code.Souls.Core;
using Code.Utility;
using UnityEngine;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class ElementAttackPassive : EnhanceablePassiveLogic, ICloneable
    {
        [SerializeField] private float damageModifier;

        private float _prevModifier;
        private DamageModule _damageModule;
        
        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);
            
            _damageModule = _owner.GetModule<DamageModule>();
            Debug.Assert(_damageModule != null, $"Stat compo is null : {_owner}");
        }

        public override void Equip(ModuleOwner _)
        {
            _damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
        }

        public override void UnEquip(ModuleOwner _)
        {
            _damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
        }

        private void HandleBeforeDamageCalculate(DamageContext context)
        {
            context.DamageModifiers.Add(HandleDamageModifier);
        }

        private float HandleDamageModifier(IDamageable damageable)
        {
            if (_owner is Entity ownerEntity && damageable is Entity targetEntity)
            {
                bool isOwnerHasElement = EntityUtility.HasElement(ownerEntity, out SoulType ownerType);
                bool isTargetHasElement = EntityUtility.HasElement(targetEntity, out SoulType targetType);

                if ((isOwnerHasElement && isTargetHasElement) == false) return 0f;
                
                bool isElementAttack = ownerType != targetType;
                return isElementAttack ? damageModifier : 0f;
            }

            return 0f;
        }

        public override void Enhance(float enhancementMultiplier)
        {
            _prevModifier = damageModifier;
            damageModifier *= enhancementMultiplier;
        }

        public override void Rollback()
        {
            damageModifier = _prevModifier;
        }

        public object Clone() => MemberwiseClone();
    }
}