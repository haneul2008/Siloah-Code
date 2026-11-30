using DependencyInjection.Runtime;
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
        [Inject] private ComboManager _comboManager;

        [SerializeReference, SubclassSelector] private IContextModify<DamageContext> modifier;
        [SerializeField] private int maxAddCount;
        [SerializeField] private int needCombo;
        
        protected override void OnActivate(ModuleOwner target)
        {
            _comboManager.OnComboCountChanged += HandleComboCountChanged;
            DamageModule damageModule = target.GetModule<DamageModule>();
            
            damageModule.OnBeforeDamageCalculate += HandleBeforeDamageCalculate;
            
            HandleComboCountChanged(_comboManager.ComboCount);
        }

        protected override void OnDeactivate(ModuleOwner target)
        {
            _comboManager.OnComboCountChanged -= HandleComboCountChanged;
            DamageModule damageModule = target.GetModule<DamageModule>();
            
            damageModule.OnBeforeDamageCalculate -= HandleBeforeDamageCalculate;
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
