using System;
using Code.Combat;
using Code.Contexts.Combats;
using Code.Modules;
using Code.Skills.Core;
using Code.Skills.Passives.Base;
using Code.Skills.Passives.ContextModifiers;
using UnityEngine;

namespace Code.Skills.Passives.Impl
{
    [Serializable]
    public class ComboPassive : PassiveLogic
    {
        [SerializeReference, SubclassSelector] private IContextModify<DamageContext> modifier;
        [SerializeField] private int maxAddCount;
        [SerializeField] private int needCombo;
        
        public override void Equip(ModuleOwner target)
        {
            ComboManager.Instance.OnComboCountChanged += HandleComboCountChanged;
            DamageModule damageModule = target.GetModule<DamageModule>();
            
            damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
            
            HandleComboCountChanged(ComboManager.Instance.ComboCount);
        }

        public override void UnEquip(ModuleOwner target)
        {
            ComboManager.Instance.OnComboCountChanged -= HandleComboCountChanged;
            DamageModule damageModule = target.GetModule<DamageModule>();
            
            damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
            
            if (modifier is IEnhanceable enhanceable)
            {
                enhanceable.Rollback();
            }
        }

        private void HandleComboCountChanged(int comboCount)
        {
            if (modifier is IEnhanceable enhanceable)
            {
                int comboAdder = Mathf.Clamp(comboCount / needCombo, 0, maxAddCount);
                
                enhanceable.Enhance(comboAdder);
            }
        }

        private void HandleBeforeDamageCalculate(DamageContext context) => modifier.Modify(context);
    }
}