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
        [SerializeField] private Transform slashTrm;

        private ComboSlashStep _currentComboSlashStep;
        private SkillSummon<ComboSlashContext, ComboSlashSkillDataSO> _comboSummon;

        public override void InitializeSkill(ModuleOwner owner, SkillDataSO skillData)
        {
            base.InitializeSkill(owner, skillData);

            _currentComboSlashStep = _castedData.comboSteps[0];
            AddCostAndRequire(_currentComboSlashStep);
            
            ComboManager.Instance.OnComboCountChanged += HandleComboCountChanged;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            
            ComboManager.Instance.OnComboCountChanged -= HandleComboCountChanged;
            if(_currentComboSlashStep != null)
                RemoveCostAndRequire(_currentComboSlashStep);
        }

        private void HandleComboCountChanged(int comboCount)
        {
            if(_isUsing) return;
            
            foreach (ComboSlashStep comboStep in _castedData.comboSteps)
            {
                if (comboCount > comboStep.comboCount) continue;
                
                if(_currentComboSlashStep == comboStep) return;

                RemoveCostAndRequire(_currentComboSlashStep);
                AddCostAndRequire(comboStep);
                
                _currentComboSlashStep = comboStep;
                _castedData.StateData = _currentComboSlashStep.stateData;
                
                return;
            }
        }

        private void RemoveCostAndRequire(ComboSlashStep comboSlashStep)
        {
            _castedData.costConsumptions.RemoveAll(item => comboSlashStep.costs.Contains(item));
            _castedData.requirements.RemoveAll(item => comboSlashStep.requires.Contains(item));
        }

        private void AddCostAndRequire(ComboSlashStep comboSlashStep)
        {
            _castedData.costConsumptions.AddRange(comboSlashStep.costs);
            _castedData.requirements.AddRange(comboSlashStep.requires);
        }

        protected override void ExecuteSkill()
        {
            GameObject instance = Instantiate(_currentComboSlashStep.prefab);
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
            
            HandleComboCountChanged(ComboManager.Instance.ComboCount);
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