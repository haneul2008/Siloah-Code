using DependencyInjection.Runtime.Extensions;
using DependencyInjection.Runtime;
using Code.Combat;
using Code.Combat.Attacks;
using Code.Contexts.Combats;
using Code.Contexts.Summons;
using Code.Modules;
using Code.Skills.Core;
using UnityEngine;

namespace Code.Skills.ActiveSkills.UltimateSkills.ComboSlashSkills
{
    public class ComboSlashSkill : ActiveSkill<ComboSlashSkillDataSO>
    {
        [Inject] private Injector _injector;

        [Inject] private ComboManager _comboManager;

        [SerializeField] private Transform slashTrm;

        private ComboSlashStep _currentComboSlashStep;
        private SkillSummon<ComboSlashContext, ComboSlashSkillDataSO> _comboSummon;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _currentComboSlashStep = _castedData.comboSteps[0];
            SetSkillRules(_currentComboSlashStep.costs, _currentComboSlashStep.requires, _injector);
            
            _comboManager.OnComboCountChanged += HandleComboCountChanged;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            if (_comboManager != null)
                _comboManager.OnComboCountChanged -= HandleComboCountChanged;
        }

        private void HandleComboCountChanged(int comboCount)
        {
            if(_isUsing) return;
            
            foreach (ComboSlashStep comboStep in _castedData.comboSteps)
            {
                if (comboCount > comboStep.comboCount) continue;
                
                if(_currentComboSlashStep == comboStep) return;

                SetSkillRules(comboStep.costs, comboStep.requires, _injector);
                
                _currentComboSlashStep = comboStep;
                _castedData.StateData = _currentComboSlashStep.stateData;
                
                return;
            }
        }

        protected override void ExecuteSkill()
        {
            GameObject instance = _injector.Instantiate(_currentComboSlashStep.prefab);
            _comboSummon = instance.GetComponent<SkillSummon<ComboSlashContext, ComboSlashSkillDataSO>>();
            
            if(_comboSummon is IAttackable attackable == false)
            {
                _comboSummon.Release();
                OnSkillEndEvent?.Invoke(this);
                return;
            }

            DamageContext dmgContext = CalculateDamage(_currentComboSlashStep.attackData, attackable, out _);
            ComboSlashContext context = new ComboSlashContext(_entity, slashTrm.position, transform.eulerAngles,
                this, SkillData, dmgContext, _currentComboSlashStep);
                
            _comboSummon.SetUp(context);
            DoEndSkill(_currentComboSlashStep.duration, Release);
            
            HandleComboCountChanged(_comboManager.ComboCount);
        }

        public override void EndImmediately()
        {
            base.EndImmediately();

            Release();
        }

        private void Release()
        {
            _comboSummon?.Release();
            _comboSummon = null;
        }
    }
}
